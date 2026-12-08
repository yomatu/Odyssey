
using UnityEngine;

    /// <summary>
    /// 玩家冲刺状态
    /// <para>
    /// 进入时候会给玩家一个强烈的向前推力
    /// 在持续时间内维持冲刺运动
    /// 在结束时会根据是否在地面上, 来切换到空闲状态或跳跃状态或下落状态 walk fall状态
    /// </para>
    /// </summary>
public class DashPlayerState : PlayerState
{


    /// <summary>
    /// 当玩家进入冲刺状态的时候调用
    /// 垂直速度清零(防止下落或跳跃干扰)
    /// 设置水平速度为  角色前方*冲刺力度
    /// 触发冲刺开始事件(用于播放动画,音效等)       
    /// </summary>
    /// <param name="player">玩家实例</param>
    protected override void OnEnter(Player player)
    {

        //清空垂直速度(防止下落或跳跃干扰)
       player.verticalVelocity = Vector3.zero;
       
       
       player.lateralVelocity = player.transform.forward * player.stats.current.dashForce;
    
        //触发冲刺开始事件(用于播放动画,音效等)
        player.playerEvents.OnDashStarted.Invoke();
    }


    /// <summary>
    /// 当玩家退出冲刺状态的时候调用
    /// 限制水平速度在最大速度范围之内 不超过topSpeed
    /// 触发冲刺结束事件(用于播放动画,音效等)
    /// </summary>
    /// <param name="player">玩家实例</param>
    protected override void OnExit(Player player)
    {
        
        //限制水平速度在最大速度范围内
        player.lateralVelocity = Vector3.ClampMagnitude(
            player.lateralVelocity, player.stats.current.topSpeed);

        //触发冲刺结束事件(用于播放动画,音效等)
        player.playerEvents.OnDashEnded.Invoke();

    }

    /// <summary>
    /// 每帧调用,
    ///  用于更新玩家在冲刺状态下的行为(冲刺逻辑)
    /// 允许在冲刺过程中跳跃
    /// 如果超过冲刺持续时间, 
    /// 在地面上,则会切换到walk状态
    ///  在空中,则会切换到下落状态  fall状态
    /// </summary>
    /// <param name="player">玩家实例</param>

    protected override void OnStep(Player player)
    {
        //在冲刺过程中, 玩家可以跳跃
        player.Jump();
        //判断是否超过冲刺持续时间
        if (timeSinceEntered > player.stats.current.dashDuration)
        {
           if (player.isGrounded)
           {
               //超过冲刺持续时间, 切换到walk状态
               player.states.Change<WalkPlayerState>();
           }
           else
           {
               //超过冲刺持续时间, 切换到fall状态
               player.states.Change<FallPlayerState>();
           }
         
         
        }
      
    }


    /// <summary>
    /// 碰撞检测逻辑
    ///  - 冲刺状态与物体接触时:
    ///     1.推动物体刚体
    ///     2.墙面阻力处理(防止墙面无限加速)
    ///     3. 抓杆逻辑
    /// </summary>
    /// <param name="player"></param>
    /// <param name="other"></param>
    public override void OnContact(Player player, Collider other)
    {
        //推动其他物体
        //player.PushRigidbody(other); 

        //墙面阻力处理
       // player.WallDrag(other);

        //抓杆
       //    player.GrabPole(other);

    }



}
        