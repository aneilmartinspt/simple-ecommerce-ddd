using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using OrderManagement.Infrastructure.Persistence;

#nullable disable

namespace OrderManagement.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder.HasAnnotation("ProductVersion", "10.0.0");

        modelBuilder.Entity("OrderManagement.Domain.Entities.Order", b =>
        {
            b.Property<Guid>("Id").HasColumnType("TEXT");
            b.Property<DateTime>("CreatedAt").IsRequired().HasColumnType("TEXT");
            b.Property<Guid>("CustomerId").IsRequired().HasColumnType("TEXT");
            b.Property<string>("Status").IsRequired().HasMaxLength(20).HasColumnType("TEXT");
            b.Property<decimal>("TotalAmount").IsRequired().HasColumnType("decimal(18,2)");
            b.HasKey("Id");
            b.HasIndex("CustomerId");
            b.HasIndex("Status");
            b.HasIndex("CreatedAt");
            b.ToTable("Orders");
        });

        modelBuilder.Entity("OrderManagement.Domain.Entities.OrderItem", b =>
        {
            b.Property<Guid>("Id").HasColumnType("TEXT");
            b.Property<Guid>("OrderId").IsRequired().HasColumnType("TEXT");
            b.Property<string>("ProductName").IsRequired().HasMaxLength(200).HasColumnType("TEXT");
            b.Property<int>("Quantity").IsRequired().HasColumnType("INTEGER");
            b.Property<decimal>("UnitPrice").IsRequired().HasColumnType("decimal(18,2)");
            b.HasKey("Id");
            b.HasIndex("OrderId");
            b.ToTable("OrderItems");
        });

        modelBuilder.Entity("OrderManagement.Domain.Entities.OrderItem", b =>
        {
            b.HasOne("OrderManagement.Domain.Entities.Order", null)
                .WithMany("Items")
                .HasForeignKey("OrderId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });

        modelBuilder.Entity("OrderManagement.Domain.Entities.Order", b =>
        {
            b.Navigation("Items");
        });
#pragma warning restore 612, 618
    }
}
