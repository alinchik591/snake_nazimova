using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace snake_nazimova
{
    /// <summary>Типы еды и бонусов.</summary>
    public enum FoodType
    {
        Normal,  /// <summary>Обычная еда</summary>
        Golden,  /// <summary>Золотое яблоко</summary>
        Scissors,/// <summary>Ножницы</summary>
        Freeze,  /// <summary>Заморозка</summary>
        Ghost    /// <summary>Призрак</summary>
    }

    /// <summary>Объект на игровом поле: еда или бонус.</summary>
    public class Food
    {
        public Point Pos { get; set; }
        public FoodType Type { get; set; }
        public int Score { get; set; }
        public int Life { get; set; }
    }
}

