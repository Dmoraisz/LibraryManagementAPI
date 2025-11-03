using LibraryManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Infrastructure.Persistence.Configuration
{
    public class BookLoanConfiguration : IEntityTypeConfiguration<BookLoan>
    {
        public void Configure(EntityTypeBuilder<BookLoan> builder)
        {
            builder.ToTable("BookLoan");
            builder.HasKey(l => l.Id);
            builder.Property(l => l.UserId)
                .IsRequired()
                .HasColumnType("INT");
            builder.Property(l => l.BookId)
                .IsRequired()
                .HasColumnType("INT");
            builder.Property(l => l.BorrowedAt)
                .IsRequired()
                .HasColumnType("DATETIME");
            builder.Property(l => l.DueDate)
                .IsRequired()
                .HasColumnType("DATETIME");
            builder.Property(l => l.ReturnedAt)
                .HasColumnType("DATETIME");

            builder.HasOne(l => l.User)
                .WithMany(u => u.BookLoans)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(l => l.Book)
               .WithMany(u => u.BookLoans)
               .HasForeignKey(l => l.BookId)
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
