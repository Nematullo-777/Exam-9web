using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class BorrowConfiguration : IEntityTypeConfiguration<Borrow>
{
    public void Configure(EntityTypeBuilder<Borrow> builder)
    {
        builder.HasKey(br => br.Id);

        builder.Property(br => br.BorrowDate)
            .IsRequired();

        builder.Property(br => br.ReturnDate)
            .IsRequired(false);

        builder.HasOne(br => br.Book)
            .WithMany(b => b.Borrows)
            .HasForeignKey(br => br.BookId);

        builder.HasOne(br => br.Member)
            .WithMany(m => m.Borrows)
            .HasForeignKey(br => br.MemberId);
    }
}
