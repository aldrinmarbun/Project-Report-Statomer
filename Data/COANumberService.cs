using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.EntityFrameworkCore;
using Report.Data;
using Report.Models;

namespace TaxIdnProject.Data
{
    public class COANumberService
    {
        private readonly internalDbContext _context;
        private Object __lockingObject;
        private int a = 10;

        
        //DbContextOptions _options = (new DbContextOptionsBuilder())
        //                                    .UseSqlServer("Data Source=localhost\\SQLEXPRESS;"
        //                                                 +"Initial Catalog=Report.Data;"
        //                                                 +"Integrated Security=True;"
        //                                                 +"Multiple Active Result Sets=True;"
        //                                                 +"Trust Server Certificate=True").Options;


        // This Context will Always lives 
        private class internalDbContext : DbContext {          
     

            public internalDbContext(DbContextOptions b) : base(b)
            {
                
            }

            public DbSet<Report.Models.COANumberArchive> CoaNumberContext { get; set; } = default!;
            protected override void OnModelCreating(ModelBuilder modelBuilder) {
                modelBuilder.Entity<COANumberArchive>().ToTable("tbInspectionCOA_Archive");
            }

        }


        public COANumberService(string _connString)
        {
            // OLD : incase break
            //Dont take param


            // New __
            _context = new internalDbContext((new DbContextOptionsBuilder()).UseSqlServer(_connString).Options);
            __lockingObject = new Object();
        }


        public int getNewCOANumber(DateTime timestamp) {
            int coaNumber = -1;
            lock (__lockingObject){
                //  Against Empty  table
                //  Seeding
                if (!_context.CoaNumberContext.Any()) {
                    COANumberArchive seedData = new COANumberArchive() { COANum = 0 , RequestTimeStamp= DateTime.MinValue };
                    _context.Add(seedData);
                    _context.SaveChanges();
                }

                int latestCoaNumber = -1;              
       

                bool isAnyCOAInYear = _context.CoaNumberContext.Any(c => c.RequestTimeStamp.Year == timestamp.Year);
                COANumberArchive newData = new COANumberArchive() {RequestTimeStamp = timestamp };

                if (isAnyCOAInYear)
                {
                    // Will always exist
                    latestCoaNumber = _context.CoaNumberContext.Where(c => c.RequestTimeStamp.Year == timestamp.Year)
                                              .MaxBy(coaNum => coaNum.COANum)?
                                              .COANum + 1 ?? 1;
                }
                else 
                {

                    latestCoaNumber = 1;
                }

                newData.COANum = latestCoaNumber;
                _context.Add(newData);
                _context.SaveChanges();
                coaNumber = latestCoaNumber;
            }
            return coaNumber;
        }
    }
}
