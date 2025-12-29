using GymManagementDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Data.Configrations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x => x.Name)
                .HasColumnType("Varchar")
                .HasMaxLength(50);

            builder.Property(x => x.Description)
                .HasColumnType("Varchar")
                .HasMaxLength(200);

            builder.Property(x => x.Price)
                .HasPrecision(10, 2);

            builder.ToTable(Tb=>
            {
                Tb.HasCheckConstraint("PlanDurationVheck", "DurationDays Between 1 And 365");

            });

        }
    }
}
