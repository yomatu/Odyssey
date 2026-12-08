

using System.Numerics;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;



/// <summary>
/// 第二课存在一些问题,为什么在空中角色移动会悬空,为什么无法执行顺利的移动跳跃切换
/// 第二课跟了一遍没问题, 会不会是第一课的bug?
/// 不是,是entity的逻辑错误导致的问题
///
/// 
/// </summary>
public class Player : Entity<Player>
{                     //继承自通用的Entity<Player>基类 

    //玩家事件(受伤,死亡,拾取物品等触发的事件)
    public PlayerEvents playerEvents;
    
     /// <summary>
     /// 玩家输入管理器实例
     /// </summary>
     public PlayerInputManager inputs { get; protected set; }
     
     /// <summary>
     /// 玩家数值管理实例
     /// </summary>
    public PlayerStatsManager stats { get; protected set; }
     
     
     /// <summary> 玩家已跳跃的次数（用于多段跳） </summary>
    public int jumpCounter { get; protected set; }

     /// <summary> 玩家已空中冲刺的次数（用于多段冲刺） </summary>
    public int airDashCounter { get; protected set; }

     /// <summary> 最后一次冲刺的时间 </summary>    
    public float lastDashTime { get; protected set; }
     
     
     /// <summary> 玩家是否在水中 </summary>
    public bool onWater { get; protected set; }

     /// <summary> 生命值实例 </summary>
    public Health health { get; protected set; }
   
     /// <summary> 玩家是否正在持有物品</summary>
    public bool holding { get; protected set; }


     // 这里是对的.说明问题出现在       InitializeInputs(); 方法里面
    //    protected override void Awake()
    // {
    //     base.Awake();
    //     inputs = GetComponent<PlayerInputManager>(); // 或者 GetComponentInChildren
    //     // 强烈建议添加检查
    //     if (inputs == null) {
    //         Debug.LogError("PlayerInputManager component is missing on the Player GameObject!", this);
    //     }
    // }

    
    protected override void Awake()
    {
         base.Awake();
         InitializeInputs();
         InitializeStats();
         InitializeHealth();
         InitializeTag();
         //监听落地事件,重置跳跃/空中技能次数
         entityEvents.OnGroundEnter.AddListener(()=> 
         {
            ResetJumps();
            ResetAirDash();
            });
         
    }
    
     
     //初始化输入
     //问题出在这里.忘记写了 inputs = 导致的初始化失败
     protected virtual void InitializeInputs() => inputs = GetComponent<PlayerInputManager>();
  
     //初始化数值
      protected virtual void InitializeStats() => stats = GetComponent<PlayerStatsManager>();
    
      // 初始化生命
      protected virtual void InitializeHealth() => health = GetComponent<Health>();
      
      // 初始化标签（标记为 Player）因为要碰撞的目标是玩家
      protected virtual void InitializeTag() => tag = GameTags.Player;
      
      /// <summary>
      /// 在指定方向上平滑移动玩家(加速度控制)
      /// </summary>
      /// <param name="direction"></param>
      public virtual void Accelerate(Vector3 direction)
      {
          //根据是否按下Run键,是否在地面,决定不同的转向阻尼与加速度
          // var turningDrag = isGrounded && inputs.GetRun()
          //     ? stats.current.runningTurningDrag
          //     : stats.current.turningDrag;
          //
          // var acceleration = isGrounded && inputs.GetRun()
          //     ? stats.current.runningAcceleration
          //     : stats.current.acceleration;
          //
          // //空中与地面不同
          // var finalAcceleration = isGrounded ? acceleration : stats.current.airAcceleration;
          //
          // var topSpeed = inputs.GetRun() ? stats.current.runningTopSpeed : stats.current.topSpeed;
          //
          
          var turningDrag = stats.current.turningDrag;
          
          var acceleration =  stats.current.acceleration;
          
          //空中与地面不同
          var finalAcceleration =  acceleration;
          
          var topSpeed = stats.current.topSpeed;
          
          
          //调用底层Accelerate(方向,转向阻尼,加速度,最大速度)
          Accelerate(direction, turningDrag , finalAcceleration, topSpeed);


          // //如果刚松开跑步键,限制最大速度,避免瞬间超速
          // if (inputs.GetRunUp())
          // {
          //     lateralVelocity = Vector3.ClampMagnitude(lateralVelocity, topSpeed);
          // }


      }


      
      
      /// <summary>
      /// 在指定方向上平滑移动玩家(匍匐状态的参数)
      /// </summary>
      /// <param name="direction"></param>
      public virtual void CrawlingAccelerate(Vector3 direction) =>
          Accelerate(direction, stats.current.crawlingTurningSpeed, 
          stats.current.crawlingAcceleration, stats.current.crawlingTopSpeed);
     

    /// <summary>
    /// 在后空翻状态中平滑移动玩家(后空翻参数)
    /// </summary>
    /// <param name="direction">相机方向</param>
    public virtual void BackflipAcceleration() 
    {
        var direction = inputs.GetMovementCameraDirection();
        Accelerate(direction,stats.current.backflipTurningDrag,
        stats.current.backflipAirAcceleration,
        stats.current.backflipTopSpeed);

    }

      /// <summary>
      /// 平滑减速(使用decleration参数)
      /// </summary>
      /// <param name="deceleration"></param>

      public virtual void Decelerate() => Decelerate(stats.current.decleration);

    


      /// <summary>
      /// 平滑减速(使用摩擦力参数)
      /// </summary>
      public virtual void Friction()
      {
          if (OnSlopingGround())
          {
              Decelerate(stats.current.slideForce);//在斜坡上使用斜坡摩擦
          }
          else
          {
              Decelerate(stats.current.friction); //普通摩擦
          }
          
      }
              
      /// <summary>
      /// 根据相机方向来平滑移动玩家
      /// </summary>
      public virtual void AccelerateToInputDirection()
      {
            //输入相对于相机的方向
          var inputDirection = inputs.GetMovementCameraDirection();
          
          Accelerate(inputDirection);
      }
      
      
      /// <summary> 
      /// 平滑朝向某个方向旋转(陆地旋转速度)
      /// </summary>
      public virtual void FaceDirectionSmooth(Vector3 direction) =>
          FaceDirection(direction, stats.current.rotationSpeed);


      public virtual void Gravity()
      {

          //isGrounded = false;
          
          if (!isGrounded && verticalVelocity.y > -stats.current.gravityTopSpeed)
          {
              var speed = verticalVelocity.y;
              //上升时使用普通重力,下落时用更强的下落重力
              var force = verticalVelocity.y > 0 ? stats.current.gravity : stats.current.fallGravity;

              speed -= force * gravityMultiplier * Time.deltaTime;

              // 限制最大下落速度
              speed = Mathf.Max(speed, -stats.current.gravityTopSpeed);

              verticalVelocity = new Vector3(0, speed, 0);

          }
      }

      /// <summary>
      /// 通过 snap 力量强制把玩家贴到地面上
      /// </summary>
      public virtual void SnapToGround() => SnapToGround(stats.current.snapForce);
      
      /// <summary>
      /// 对玩家造成伤害（带击退与受伤反应）
      /// </summary>
      /// <param name="amount">要扣除的生命值</param>
      /// <param name="origin">伤害来源位置（用于计算击退方向）</param>
      public override void ApplyDamage(int amount, Vector3 origin)
      {
          if (!health.isEmpty && !health.recovering) // 确保玩家未死亡且不在恢复无敌状态
          {
              health.Damage(amount); // 扣血
              var damageDir = origin - transform.position; // 计算受击方向
              damageDir.y = 0; // 忽略垂直方向
              damageDir = damageDir.normalized;
              FaceDirection(damageDir); // 面向攻击方向(获得力被击飞)

              // 受伤时向后击退
              lateralVelocity = -transform.forward * stats.current.hurtBackwardsForce;

              if (!onWater) // 如果不在水中，则会被击飞向上并进入受伤状态
              {
                  verticalVelocity = Vector3.up * stats.current.hurtUpwardForce;
                  states.Change<HurtPlayerState>();
              }

              playerEvents.OnHurt?.Invoke(); // 触发受伤事件

              // 如果血量空了 -> 死亡
              // if (health.isEmpty)
              // {
              //     Throw(); // 丢掉物品
              //     playerEvents.OnDie?.Invoke(); // 触发死亡事件
              // }
          }
      }

        /// <summary>
        /// 判断玩家是否可以起立
        /// 通过SphereCast检测头顶是否有障碍物
        /// </summary>
        /// <returns></returns>
        public virtual bool canStandUp() => !SphereCast(Vector3.up,originalHeight);

        /// <summary>
        /// 后空翻
        /// </summary>

        public virtual void Backflip(float force)
        {
            if (stats.current.canBackflip && !holding)
            {
                //上跳力
                verticalVelocity = Vector3.up * stats.current.backflipJumpHeight;

                //向后退力
                lateralVelocity = -transform.forward * force; 
                //切换到后空翻状态
                states.Change<BackflipPlayerState>();
                //触发后空翻事件
                playerEvents.OnBackflip?.Invoke();
            }
            
        }

    /// <summary>
    /// 重置空中冲刺次数(回到0,常用于落地时)
    /// </summary>
    public virtual void ResetAirDash() => airDashCounter = 0;


    


    /// <summary>
    /// 冲刺处理(地面冲刺,空中冲刺)
    /// </summary>
    public virtual void Dash()
    {
        //是否可以进行空中冲刺
       var canAirDash = stats.current.canAirDash&&
       !isGrounded && airDashCounter < stats.current.allowedAirDashes;

       //是否可以进行地面冲刺(冷却结束)
       var canGroundDash = stats.current.canGroundDash&&
       isGrounded && Time.time - lastDashTime > stats.current.groundDashCooldown;

        //如果按下冲刺键,且符合条件
        if(inputs.GetDashDown() && (canAirDash || canGroundDash))
        {
           if(!isGrounded) airDashCounter++; //空中冲刺次数增加

            lastDashTime = Time.time; //记录冲刺时间

            states.Change<DashPlayerState>();//切换到冲刺状态

        }


    }



      /// <summary>
      /// 重置跳跃计数(回到0,常用于落地时)
      /// 这里的reset拼写错误但是没有影响实际逻辑判断,问题在哪里呢
      /// </summary>
      public virtual void ResetJumps() => jumpCounter = 0;  
      

/// <summary>
/// 设置玩家的跳跃次数为指定值(特殊用途)
/// </summary>
/// <param name="amount"></param>
     public virtual void SetJump(int amount) => jumpCounter = amount;

      
      /// <summary>
      /// 如果玩家不在地面上,切换到下落状态
      /// </summary>
      public virtual void Fall()
      {
          if (!isGrounded)
          {
              states.Change<FallPlayerState>();
          }
      }
      
      /// <summary>
      /// 执行跳跃逻辑(包括多段跳跃,土狼跳,持物判定)
      /// </summary>
      public virtual void Jump()
      {
          //是否可以进行二段/ 多段跳

          var canMultiJump = (jumpCounter > 0) && (jumpCounter < stats.current.multiJumps);
          
          //土狼跳判定(离地面一小段时间后仍然可以进行跳跃操作)

          var canCoyoteJump = (jumpCounter == 0) && (Time.time < lastGroundTime + stats.current.coyoteJumpThreshold);

         // isGrounded = true;
          
          // //是否允许在持物状态下跳跃
          //
          // var holdJump = !holding || stats.current.canJumpWhileHolding;

          
          //地面  / 轨道 /多段跳 / 土狼跳条件满足时才允许跳跃
          if ((isGrounded || canMultiJump || canCoyoteJump))
          {
              if (inputs.GetJumpDown()) //按下跳跃键
              {
                    Jump(stats.current.maxJumpHeight);
              }
              
          }
          
          
          //松开跳跃键时,如果还在上升,限制为最小跳跃高度(实现"按的短跳得低"的效果),早松手就早限制
          if (inputs.GetJumpUp()&& (jumpCounter > 0)&& (verticalVelocity.y > stats.current.minJumpHeight))
          {
              verticalVelocity = Vector3.up* stats.current.minJumpHeight;
          }
          
          

      }

      /// <summary>
      ///执行一个标准的向上跳跃 
      /// </summary>
      /// <param name="height"></param>
      public virtual void Jump(float height)
      {
          jumpCounter++; //增加跳跃计数
          verticalVelocity = Vector3.up * height; //设置垂直速度
          // 切换为下落状态(跳起后最终会落下)
          states.Change<FallPlayerState>();

          //触发跳跃事件
          playerEvents.OnJump?.Invoke();

      }
      
      
}
