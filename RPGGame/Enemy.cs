using System;
using System.Collections.Generic;
using System.Text;

namespace RPGGame
{
    public class Enemy
    {
        private string name;
        private int HP;
        private int kougeki;

        public int Attack()
        {
            Random rnd = new Random();
            return rnd.Next(1, kougeki);
        }
        public void OnDamage(int damage) 
        {
            HP -= damage;
        }

        public int Attack2()
        {
            Random rnd = new Random();
            return rnd.Next(1, kougeki);
        }

        //private int Attack attack = new Attack();

        //string name = "スライム";
        //int HP = 50;
        //int kougeki = 10;



    }
}
