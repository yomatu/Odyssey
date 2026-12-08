using UnityEngine;

// 这里不是抽象类
public class PlayerStats : EntityStats<PlayerStats>
{
    //------------------{基础属性}------------------//
    [Header("General Stats")] 
    public float pushForce = 4f;    //推动物体的力量

    public float snapForce = 15f;   //将角色贴合到地面的吸附力

    public float slideForce = 10f;  //下坡滑动的额外推力

    public float rotationSpeed = 970f; //玩家角色的旋转速度(度/秒)

    public float gravity = 38f;     //普通重力加速度

    public float fallGravity = 65f;  //下落时额外重力加速度

    public float gravityTopSpeed = 50f;  //重力作用下的最大下落速度
        
    //------------------{运动属性}------------------//
    [Header("Motion Stats")] 
    public bool applySlopeFactor = true;//是否考虑坡度因子

    public float acceleration = 13f;    //加速度

    public float decleration = 28f;     //减速度

    public float friction = 28f;        //地面摩擦力

    public float slopeFriction = 18f;   //坡面摩擦力

    public float topSpeed = 6f;         //最高速度   

    public float turningDrag = 28f;     //转向时的阻力

    public float airAcceleration = 32f; //空中加速度

    public float brakeThreshold = -0.8f;//刹车判定阈值

    public float slopeUpwardForce = 25f;//上坡时额外推力
    
    public float slopeDownwardForce = 28f;//下坡时额外推力


            
    //------------------{跳跃}------------------//
    [Header("Jump Stats")]
    //允许的额外跳跃次数(多段跳)
    public int multiJumps = 1;
    //土狼跳判定时间(离地后还能跳的时间窗口)
    public float coyoteJumpThreshold = 0.15f;
    //最大跳跃高度
    public float maxJumpHeight = 17f;
    //最小跳跃高度(轻按跳)
    public float minJumpHeight = 10f;

    
    //==============================【受伤反应】==============================//
    [Header("Hurt Stats")]
    public float hurtUpwardForce = 10f;        // 受伤时向上的力
    public float hurtBackwardsForce = 5f;      // 受伤时向后的力

    //------------------{下蹲}------------------//
    [Header("Crouch Stats")]
    public float crouchHeight = 1f;        //下蹲的时候角色的高度
    public float crouchFriction = 10f;         //下蹲时的摩擦力


    //------------------{匍匐前进}------------------//
    [Header("Crawling Stats")]

    public float crawlingAcceleration = 8f;    //爬行时的加速度

    public float crawlingFriction = 32f;         //爬行时的摩擦力

    public float crawlingTopSpeed = 2.5f;         //爬行时的最大速度

    public float crawlingTurningSpeed = 3f;     //爬行时的转向速度


        //------------------{后空翻}------------------//
        [Header("Backflip Stats")]

        public bool canBackflip = true; //是否允许后空翻    
        public bool backflipLockMovement = true; //是否锁定后空翻时的移动方向

        public float backflipAirAcceleration = 12f; //后空翻时的空中加速度

        public float backflipTurningDrag = 2.5f; //后空翻时的转向阻力
        
        public float backflipTopSpeed = 7.5f; //后空翻时的最大速度

        public float backflipJumpHeight = 12f; //后空翻时的跳跃高度

        public float backflipGravity = 35f; //后空翻时的重力加速度

        public float backflipBackwardForce = 4f; //后空翻时的向后推力

        public float backflipBackwardTurnForce = 8f; //后空翻时的向后转向力



    //------------------{冲刺/疾跑}------------------//
    [Header("Dash Stats")]

    public bool canAirDash = true; //是否允许在空中冲刺
    public bool canGroundDash = true; //是否允许在地面上冲刺

    public float dashForce = 25f; //冲刺时的推力
    public float dashDuration = 0.3f; //冲刺持续时间

    public float groundDashCooldown = 0.5f; //地面冲刺冷却时间

    public float allowedAirDashes = 1; //允许的空中冲刺次数

}