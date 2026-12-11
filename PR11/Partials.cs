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
                int myId = id;   

                if (parttypeid == 1) 
                {
                    var cpu = db.cpu_.Find(id);
                    string igpu = "нет";
                    if (cpu.hasigpu && cpu.igpuid != null)          
                        igpu = db.igpu_.Find(cpu.igpuid).name;    
                    return "Сокет: " + db.socket_.Find(cpu.socketid).name +
                           "\nЯдер: " + cpu.numberofcores +
                           "\nБазовая частота: " + cpu.basecorefrequency + " ГГц" +
                           "\nМакс. частота: " + cpu.maxcorefrequency + " ГГц" +
                           "\nКэш L3: " + cpu.cachel3 + " МБ" +
                           "\nТепловыделение: " + cpu.thermalpower + " Вт" +
                           "\nВстроенная графика: " + igpu;
                }

                if (parttypeid == 2) 
                {
                    var gpu = db.gpu_.Find(id);
                    var ports = db.videoconnectorgpu_.Where(x => x.gpuid == myId).ToList()  
                                  .Select(x => db.videoconnector_.Find(x.videoconnectorid).name);
                    return "Интерфейс: " + db.gpuinterface_.Find(gpu.gpuinterfaceid).name +
                           "\nЧастота чипа: " + gpu.chipfrequency + " МГц" +
                           "\nВидеопамять: " + gpu.videomemory + " ГБ" +
                           "\nШина памяти: " + gpu.memorybus + " бит" +
                           "\nРекомендуемый БП: " + gpu.recommendpower + " Вт" +
                           "\nРазъёмы: " + string.Join(", ", ports);
                }

                if (parttypeid == 3) 
                {
                    var ram = db.ram_.Find(id);
                    return "Тип: " + db.memorytype_.Find(ram.memorytypeid).name +
                           "\nОбъём: " + ram.capacity + " ГБ" +
                           "\nМодулей: " + ram.count +
                           "\nЧастота: " + ram.ghz + " МГц" +
                           "\nТайминги: " + ram.timings;
                }

                if (parttypeid == 4)
                {
                    var mb = db.motherboard_.Find(id);
                    return "Сокет: " + db.socket_.Find(mb.socketid).name +
                           "\nФорм-фактор: " + db.formfactor_.Find(mb.formfactorid).name +
                           "\nТип памяти: " + db.memorytype_.Find(mb.memorytypeid).name +
                           "\nСлотов памяти: " + mb.memoryslots +
                           "\nСлотов PCI-E: " + mb.pcislots +
                           "\nПортов SATA: " + mb.sataports +
                           "\nПортов USB: " + mb.usbports;
                }

                if (parttypeid == 5) 
                {
                    var cs = db.case_.Find(id);
                    var boards = db.boardformfactorcase_.Where(x => x.caseid == myId).ToList()  
                                   .Select(x => db.formfactor_.Find(x.formfactorid).name);
                    return "Размер: " + db.casesize_.Find(cs.sizeid).name +
                           "\nСлотов расширения: " + cs.expansionslots +
                           "\nВентиляторов: " + cs.fans +
                           "\nПоддерживаемые платы: " + string.Join(", ", boards);
                }

                if (parttypeid == 6) 
                {
                    var ps = db.powersupply_.Find(id);
                    return "Мощность: " + ps.power + " Вт" +
                           "\nСертификат: " + db.certificate_.Find(ps.certificationid).name +
                           "\nВентилятор: " + db.fandimension_.Find(ps.fandimensionid).name;
                }

                if (parttypeid == 7) 
                {
                    var cool = db.processorcooler_.Find(id);
                    var sockets = db.socketprocessorcooler_.Where(x => x.processorcoolerid == myId).ToList() 
                                    .Select(x => db.socket_.Find(x.socketid).name);
                    return "Вентилятор: " + db.fandimension_.Find(cool.fandimensionid).name +
                           "\nТепловых трубок: " + cool.heatpipes +
                           "\nСкорость: " + cool.minspeed + "–" + cool.maxspeed + " об/мин" +
                           "\nШум: " + cool.noiselevel + " дБ" +
                           "\nСокеты: " + string.Join(", ", sockets);
                }

                if (parttypeid == 8) 
                {
                    var sd = db.storagedevice_.Find(id);
                    string text = "Тип: " + db.storagedevicetype_.Find(sd.storagedevicetypeid).name +
                                  "\nОбъём: " + sd.capacity + " ГБ" +
                                  "\nИнтерфейс: " + db.storagedeviceinterface_.Find(sd.storagedeviceinterfaceid).name;

                    var hdd = db.hdd_.Find(id);                  
                    if (hdd != null) text += "\nСкорость вращения: " + hdd.rotationspeed + " об/мин";

                    var ssd = db.ssd_.Find(id);                
                    if (ssd != null) text += "\nРесурс записи: " + ssd.tbw + " ТБ";

                    return text;
                }

                return "";
            }
        }
    }
}
