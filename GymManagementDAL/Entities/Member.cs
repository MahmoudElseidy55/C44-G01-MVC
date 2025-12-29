using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Entities
{
    public  class Member : GymUser
    {
        //join Date => CreatedAt of BaseEntity

        public string Photo { get; set; } = null!;


        #region Relations 
        public HealthRecord HealthRecord { get; set; } = null!;


        public ICollection<MemberShip> MemberShips { get; set; } = null!;




        public ICollection<MemberSession> memberSessions { get; set; } = null!;


        #endregion




    }
}
