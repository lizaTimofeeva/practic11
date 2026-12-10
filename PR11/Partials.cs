using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR11
{
    public partial class basepart_
    {
     
        public string TypeName
        {
            get
            {
                string[] types = { "", "Процессор", "Видеокарта", "ОЗУ", "Мат. плата",
                                   "Корпус", "Блок питания", "Кулер", "Накопитель" };
                return types[parttypeid]; 
            }
        }

        
        public string Manufacturer
        {
            get { return Core.Context.manufacturer_.Find(manufacturerid).name; }
        }

        
        public string Characteristics
        {
            get
            {
                var db = Core.Context;                     

                if (parttypeid == 1)                       
                {
                    var cpu = db.cpu_.Find(id);            
                    return "Сокет " + db.socket_.Find(cpu.socketid).name + ", ядер: " + cpu.numberofcores;
                }
                if (parttypeid == 2)                       
                {
                    var gpu = db.gpu_.Find(id);
                    return gpu.videomemory + " ГБ, нужен БП " + gpu.recommendpower + " Вт";
                }
                if (parttypeid == 3)                       
                {
                    var ram = db.ram_.Find(id);
                    return db.memorytype_.Find(ram.memorytypeid).name + ", " + ram.capacity + " ГБ";
                }
                if (parttypeid == 4)                       
                {
                    var mb = db.motherboard_.Find(id);
                    return "Сокет " + db.socket_.Find(mb.socketid).name + ", "
                         + db.formfactor_.Find(mb.formfactorid).name + ", "
                         + db.memorytype_.Find(mb.memorytypeid).name;
                }
                if (parttypeid == 5)                       
                    return db.casesize_.Find(db.case_.Find(id).sizeid).name;
                if (parttypeid == 6)                       
                    return db.powersupply_.Find(id).power + " Вт";
                if (parttypeid == 7)                       
                    return "Вентилятор " + db.fandimension_.Find(db.processorcooler_.Find(id).fandimensionid).name;
                if (parttypeid == 8)                       
                    return db.storagedevice_.Find(id).capacity + " ГБ";

                return "";                                 
            }
        }
    }
}
