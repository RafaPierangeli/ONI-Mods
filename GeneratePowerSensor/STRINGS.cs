using System;

namespace PowerSensor
{
    public class STRINGS
    {
        public class BUILDINGS
        {
            public static class STATUSITEMS
    {
        public static class POWERSENSORPRODUCTION_STATUS
        {
            public static LocString NAME = "Battery: {JoulesAvailable} / {JoulesCapacity}\nGenerating: {WattsGenerated}";

            public static LocString TOOLTIP = "Battery: {JoulesAvailable} / {JoulesCapacity}\nGenerating: {WattsGenerated}";
        }
    }

            public class PREFABS
            {
                public class POWERSENSORPRODUCTION
                {
        public static LocString NAME = "Power Production Sensor";

        public static LocString DESC = "Measures the power produced on the connected circuit.";

        public static LocString EFFECT = "Becomes Active or on Standby depending on the power produced.";

        public static LocString ABOVE = "Sensor will be on if the power produced is above {0}";

        public static LocString BELOW = "Sensor will be on if the power produced is below {0}";
    }


            }

        }

        
    }
}