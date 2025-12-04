using System;
using System.Data;
using System.Data.SqlClient;

namespace PCBuildAdvisor.DAL
{
    public class AdminDAL
    {
        private SqlHelper _db = new SqlHelper();

        public int AddComponent(int categoryId, string name, string manufacturer, string model, string desc, decimal price)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@Category_ID", categoryId),
                new SqlParameter("@Component_Name", name),
                new SqlParameter("@Component_Manufacturer", manufacturer),
                new SqlParameter("@Component_Model", model),
                new SqlParameter("@Component_Description", desc),
                new SqlParameter("@Component_ReleaseDate", DateTime.Now),
                new SqlParameter("@Component_Price", (int)price)
            };

            return Convert.ToInt32(_db.ExecuteScalar("sp_Component_Insert", p));
        }

        public void AddCPU(int id, int socketId, int cores, int baseClock, int boostClock, int tdp)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@CPU_Component_ID", id),
                new SqlParameter("@CPU_Socket_ID", socketId),
                new SqlParameter("@CPU_CoreCount", cores),
                new SqlParameter("@CPU_BaseClockGHz", baseClock),
                new SqlParameter("@CPU_BoostClockGHz", boostClock),
                new SqlParameter("@CPU_TDPWatts", tdp)
            };
            _db.ExecuteNonQuery("sp_CPU_Insert", p);
        }

        public void AddGPU(int id, int memory, int coreClock, int boostClock, int tdp, int length)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@GPU_Component_ID", id),
                new SqlParameter("@GPU_MemorySizeGB", memory),
                new SqlParameter("@GPU_CoreClockMHz", coreClock),
                new SqlParameter("@GPU_BoostClockMHz", boostClock),
                new SqlParameter("@GPU_TDPWatts", tdp),
                new SqlParameter("@GPU_LengthMM", length)
            };
            _db.ExecuteNonQuery("sp_GPU_Insert", p);
        }

        public void AddRAM(int id, string type, int capacity, int speed)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@RAM_Component_ID", id),
                new SqlParameter("@RAM_MemoryType", type),
                new SqlParameter("@RAM_CapacityGB", capacity),
                new SqlParameter("@RAM_SpeedMHz", speed)
            };
            _db.ExecuteNonQuery("sp_RAM_Insert", p);
        }

        public void AddStorage(int id, string type, int capacity, string formFactor)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@Storage_Component_ID", id),
                new SqlParameter("@Storage_Type", type),
                new SqlParameter("@Storage_CapacityGB", capacity),
                new SqlParameter("@Storage_FormFactor", formFactor)
            };
            _db.ExecuteNonQuery("sp_Storage_Insert", p);
        }

        public void AddMotherboard(int id, int socketId, string chipset, string memType, int slots)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MB_Component_ID", id),
                new SqlParameter("@MB_Socket_ID", socketId),
                new SqlParameter("@MB_Chipset", chipset),
                new SqlParameter("@MB_MemoryType", memType),
                new SqlParameter("@MB_MemorySlots", slots)
            };
            _db.ExecuteNonQuery("sp_Motherboard_Insert", p);
        }

        public void AddPSU(int id, int wattage)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@PSU_Component_ID", id),
                new SqlParameter("@PSU_Wattage", wattage)
            };
            _db.ExecuteNonQuery("sp_PSU_Insert", p);
        }

        public void AddChassis(int id, string formFactor, int maxGpu, int maxCooler, int fans)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@Chassis_Component_ID", id),
                new SqlParameter("@Chassis_FormFactor", formFactor),
                new SqlParameter("@Chassis_MaxGPULengthMM", maxGpu),
                new SqlParameter("@Chassis_MaxCoolerHeightMM", maxCooler),
                new SqlParameter("@Chassis_FansIncluded", fans)
            };
            _db.ExecuteNonQuery("sp_Chassis_Insert", p);
        }

        public void AddCooler(int id, string type, int tdp, int height, string sockets)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@Cooler_Component_ID", id),
                new SqlParameter("@Cooler_Type", type),
                new SqlParameter("@Cooler_MaxTDP", tdp),
                new SqlParameter("@Cooler_HeightMM", height),
                new SqlParameter("@Cooler_SupportedSockets", sockets)
            };
            _db.ExecuteNonQuery("sp_CPU_Cooler_Insert", p);
        }

        public DataTable GetAllSockets()
        {
            return _db.ExecuteDataTable("sp_CPU_Sockets_SelectAll", null);
        }
    }
}