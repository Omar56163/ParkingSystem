using ParkingSystem.Domain.Common;
using System;

namespace ParkingSystem.Domain.Entities
{
    public class ParkingSlot : BaseEntity
    {
        public string Code { get; private set; } = string.Empty; // e.g., A1, B2
        public int Level { get; private set; }
        public bool IsActive { get; private set; } = true;

        private ParkingSlot() { }

        public ParkingSlot(string code, int level)
        {
            Code = code;
            Level = level;
        }

        public void Deactivate() => IsActive = false;
        public void Activate() => IsActive = true;
    }
}


