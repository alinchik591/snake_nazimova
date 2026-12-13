using System;
using System.Collections.Generic;

namespace snake_game
{
    /// <summary>
    /// Управление эффектами бонусов (таймеры действия).
    /// </summary>
    public class BonusManager
    {
        private DateTime _boostUntil = DateTime.MinValue;
        private DateTime _freezeUntil = DateTime.MinValue;
        private DateTime _ghostUntil = DateTime.MinValue;

        /// <summary>Активно ли ускорение.</summary>
        public bool IsBoostActive => DateTime.Now < _boostUntil;

        /// <summary>Активна ли заморозка.</summary>
        public bool IsFreezeActive => DateTime.Now < _freezeUntil;

        /// <summary>Активен ли призрак.</summary>
        public bool IsGhostActive => DateTime.Now < _ghostUntil;

        /// <summary>Активирует ускорение на указанное время.</summary>
        public void ActivateBoost(TimeSpan d) => _boostUntil = DateTime.Now + d;

        /// <summary>Активирует заморозку на указанное время.</summary>
        public void ActivateFreeze(TimeSpan d) => _freezeUntil = DateTime.Now + d;

        /// <summary>Активирует призрак на указанное время.</summary>
        public void ActivateGhost(TimeSpan d) => _ghostUntil = DateTime.Now + d;

        /// <summary>Сбрасывает все эффекты.</summary>
        public void Reset()
        {
            _boostUntil = _freezeUntil = _ghostUntil = DateTime.MinValue;
        }

        /// <summary>
        /// Возвращает строку с активными эффектами для UI.
        /// </summary>
        public string GetStatusText()
        {
            var parts = new List<string>();
            if (IsBoostActive) parts.Add("⚡ УСКОРЕНИЕ");
            if (IsFreezeActive) parts.Add("❄ ЗАМОРОЗКА");
            if (IsGhostActive) parts.Add("👻 ПРИЗРАК");
            return string.Join("  ", parts);
        }
    }
}