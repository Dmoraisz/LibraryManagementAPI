using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Infrastructure.Persistence
{
    public class LibraryManagementDbContextFactory : IDesignTimeDbContextFactory<LibraryManagementDbContext>
    {
        public LibraryManagementDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LibraryManagementDbContext>();
            optionsBuilder.UseSqlServer("Server=(localdb)\\TESTE;Database=LibraryManager;Trusted_Connection=True;");
            return new LibraryManagementDbContext(optionsBuilder.Options);
        }
    }
}
