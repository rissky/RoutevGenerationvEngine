namespace RouteGenerationEngine
{
    using System.Collections.Generic;

    namespace NorthRidingLogistics
    {
        // --- Black-Box Solver (Students Implement This) ---

        public class RouteSolver
        {
            public List<Route> GenerateRoutes(Dataset dataset)
            {
                List<Route> routes = new List<Route>();

                // TODO: Your route generation code goes here.
                // 1. Assign every parcel in dataset.Parcels to a van in dataset.Vans.
                // 2. Make sure no van exceeds its MaxWeightKg.
                // 3. Add a Route object for each van that has at least one parcel.

                return routes;
            }
        }
    }

}
