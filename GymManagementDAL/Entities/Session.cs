using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Entities
{
    public class Session : BaseEntity
    {
        #region Properitys
        public string Description { get; set; } = null!;
        public int Capasity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        #endregion


        #region Relations 
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;


        public int TrainerId { get; set; }
        public Trainer SessionTrainer { get; set; } = null!;





        #endregion


    }
}
