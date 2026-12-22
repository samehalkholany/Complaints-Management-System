using System.Collections.Generic;

namespace WebApplication19.Models.ClsControllAbu
{
    public interface ClsAbControllProcess<Table>
    {
        public  List<Table> list();

        public void Add(Table table );

        public void Update(Table table);

        public void Delete(Table table );

        public Table GetId(int id);


        public Table SearchData(string name);








    }
}
