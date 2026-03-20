using System;

namespace PCBuilder
{
    public partial class basepart_
    {
        public string Characteristics
        {
            get
            {
                switch (parttype_?.name)
                {
                    case "CPU":
                        if (cpu_ != null)
                            return $"Ядер: {cpu_.numberofcores} | Частота: {cpu_.basecorefrequency} ГГц (макс. {cpu_.maxcorefrequency} ГГц) | Кэш L3: {cpu_.cachel3} МБ | TDP: {cpu_.thermalpower} Вт";
                        break;

                    case "GPU":
                        if (gpu_ != null)
                            return $"Частота: {gpu_.chipfrequency} МГц | Память: {gpu_.videomemory} ГБ | Шина: {gpu_.memorybus} бит | Рек. БП: {gpu_.recommendpower} Вт";
                        break;

                    case "RAM":
                        if (ram_ != null)
                            return $"Тип: {ram_.memorytype_?.name ?? "?"} | Объём: {ram_.capacity} ГБ ({ram_.count} планки) | Частота: {ram_.ghz} МГц | Тайминги: {ram_.timings}";
                        break;

                    case "Motherboard":
                        if (motherboard_ != null)
                            return $"Сокет: {motherboard_.socket_?.name ?? "?"} | Форм-фактор: {motherboard_.formfactor_?.name ?? "?"} | Слотов RAM: {motherboard_.memoryslots} | Тип памяти: {motherboard_.memorytype_?.name ?? "?"} | PCIe: {motherboard_.pcislots} | SATA: {motherboard_.sataports} | USB: {motherboard_.usbports}";
                        break;

                    case "Case":
                        if (case_ != null)
                            return $"Типоразмер: {case_.casesize_?.name ?? "?"} | Слотов расширения: {case_.expansionslots} | Вентиляторов: {case_.fans}";
                        break;

                    case "PowerSupply":
                        if (powersupply_ != null)
                            return $"Мощность: {powersupply_.power} Вт | Сертификат: {powersupply_.certificate_?.name ?? "?"} | Вентилятор: {powersupply_.fandimension_?.name ?? "?"}";
                        break;

                    case "ProcessorCooler":
                        if (processorcooler_ != null)
                            return $"Вентилятор: {processorcooler_.fandimension_?.name ?? "?"} | Теплотрубок: {processorcooler_.heatpipes} | {processorcooler_.minspeed}-{processorcooler_.maxspeed} об/мин | Шум: {processorcooler_.noiselevel} дБ";
                        break;

                    case "StorageDevice":
                        if (storagedevice_ != null)
                        {
                            if (storagedevice_.hdd_ != null)
                                return $"HDD | Ёмкость: {storagedevice_.capacity} ГБ | Интерфейс: {storagedevice_.storagedeviceinterface_?.name ?? "?"} | {storagedevice_.hdd_.rotationspeed} об/мин";
                            if (storagedevice_.ssd_ != null)
                                return $"SSD | Ёмкость: {storagedevice_.capacity} ГБ | Интерфейс: {storagedevice_.storagedeviceinterface_?.name ?? "?"} | TBW: {storagedevice_.ssd_.tbw}";
                            return $"Накопитель | Ёмкость: {storagedevice_.capacity} ГБ | Интерфейс: {storagedevice_.storagedeviceinterface_?.name ?? "?"}";
                        }
                        break;
                }

                return "Характеристики отсутствуют";
            }
        }
    }
}