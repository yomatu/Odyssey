using UnityEngine;

/// <summary>
/// 当玩家进入后空翻状态的时候调用
/// </summary>
public class BackflipPlayerState : PlayerState
{
    protected override void OnEnter(Player player)
    {
        //Debug.Log("BackflipPlayerState OnEnter");

        //设置玩家的跳跃次数为1(后空翻时只能跳跃一次不能重复跳跃)
        player.SetJump(1);


        //触发玩家的跳跃事件(用于播放动画,音效等)
        player.playerEvents.OnJump.Invoke();


        //如果配置了锁定移动方向,则锁定玩家的输入方向
        // 也就是在后空翻的时候玩家无法改变移动方向(防止玩家在后空翻时, 移动到其他方向) 
        if (player.stats.current.backflipLockMovement)
        {
            player.inputs.LockMovementDirection();
        }

    }


    /// <summary>
    /// 当玩家退出后空翻状态的时候调用(此处为空不需要额外逻辑)
    /// </summary>
    protected override void OnExit(Player player)
    {

    }

    /// <summary>
    /// 每帧调用, 用于更新后玩家在后空翻状态下的行为(后空翻逻辑)
    /// </summary>
    protected override void OnStep(Player player)
    {
        //应用自定义的重力(比普通跳跃可能更大或者更小,用于模拟后空翻弧线)
        player.Gravity(player.stats.current.backflipGravity);
    
        //处理后空翻中的速度变化(特殊加速度逻辑)
        player.BackflipAcceleration();


        //如果已经落地
        if (player.isGrounded)
        {
            //落地后将水平速度清零
            player.lateralVelocity = Vector3.zero;
            //切换到空闲状态(用于播放动画,音效等)(待机状态)
            player.states.Change<IdlePlayerState>();

        }
        //如果还在空中,并且已经开始下落(y方向速度小于0)
        else if(player.verticalVelocity.y < 0)
        {
            
            player.states.Change<BackflipPlayerState>();
        }

    
    }


    /// <summary>
    /// 当玩家在后空翻状态下与其他对象发生碰撞的时候调用
    /// </summary>
    /// <param name="player"></玩家</param>
    /// <param name="other">碰撞对象</param>
    public override void OnContact(Player player, Collider other)
    {

    }


}