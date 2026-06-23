namespace HospitalApp.ViewModels
{
    // Ward capacities (fixed by hospital)
    // General=20, ICU=10, Maternity=15, Pediatric=12
    public class DashboardViewModel
    {
        public int TotalPatients { get; set; }
        public int TotalDoctors { get; set; }
        public int ActiveAdmissions { get; set; }
        public int PendingDischarges { get; set; }

        // Ward occupancy counts
        public int GeneralOccupied { get; set; }
        public int ICUOccupied { get; set; }
        public int MaternityOccupied { get; set; }
        public int PediatricOccupied { get; set; }

        // Ward capacities
        public int GeneralCapacity => 20;
        public int ICUCapacity => 10;
        public int MaternityCapacity => 15;
        public int PediatricCapacity => 12;

        // Available beds per ward
        public int GeneralAvailable => GeneralCapacity - GeneralOccupied;
        public int ICUAvailable => ICUCapacity - ICUOccupied;
        public int MaternityAvailable => MaternityCapacity - MaternityOccupied;
        public int PediatricAvailable => PediatricCapacity - PediatricOccupied;

        // Occupancy percentages
        public int GeneralPercent => (int)((GeneralOccupied / (double)GeneralCapacity) * 100);
        public int ICUPercent => (int)((ICUOccupied / (double)ICUCapacity) * 100);
        public int MaternityPercent => (int)((MaternityOccupied / (double)MaternityCapacity) * 100);
        public int PediatricPercent => (int)((PediatricOccupied / (double)PediatricCapacity) * 100);
    }
}
