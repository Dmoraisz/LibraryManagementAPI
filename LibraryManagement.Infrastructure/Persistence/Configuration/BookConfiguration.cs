using LibraryManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Infrastructure.Persistence.Configuration
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("Books");
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(b => b.Isbn)
                .IsRequired()
                .HasMaxLength(13);
            builder.Property(b => b.Author)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(b => b.PublishedYear)
                .IsRequired()
                .HasColumnType("INT");
        }
    }
}
