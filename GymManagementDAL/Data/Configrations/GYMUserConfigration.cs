using GymManagementDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Data.Configrations
{
    public class GYMUserConfigration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {

            builder.Property(x => x.Name)
                .HasColumnType("Varchar")
                .HasMaxLength(50);

            builder.Property(x => x.Email)
                .HasColumnType("Varchar")
                .HasMaxLength(100);

            builder.Property(x => x.Phone)
                .HasColumnType("Varchar")
                .HasMaxLength(11);

            builder.ToTable(Tb =>
            {
                Tb.HasCheckConstraint("GymUserValidEmailCheck", "Email Like '_%@_%._%'");
                Tb.HasCheckConstraint("GymUserValidPhone", "Phone LIKE '01%' AND Phone NOT LIKE '%[^0-9]%'");

            });

            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();


            builder.OwnsOne(X => X.Address, AddressBuilder =>
            {
                AddressBuilder.Property(X=>X.City)
                .HasColumnName("City")
                .HasColumnType("Varchar")
                .HasMaxLength(30);

                AddressBuilder.Property(X=>X.Street)
                .HasColumnName("Street")
                .HasColumnType("Varchar")
                .HasMaxLength(30);

                AddressBuilder.Property(X => X.BuildingNo)
                .HasColumnName("BuildingNo");
            });






        }
    }
}
