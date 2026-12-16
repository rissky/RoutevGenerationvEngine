namespace RouteGenerationEngine
{
    using System.Collections.Generic;

    namespace NorthRidingLogistics
    {
        public class RouteSolver
        {
            public List<Route> GenerateRoutes(Dataset dataset)
            {
                List<Route> routes = new List<Route>();

                // Work on a copy of the parcels list so we don't modify the loaded dataset
                List<Parcel> remainingParcels = new List<Parcel>(dataset.Parcels);

                // Track each van's current weight and route in case we need a fallback pass
                Dictionary<string, double> vanWeights = new Dictionary<string, double>();
                Dictionary<string, Route> routesByVan = new Dictionary<string, Route>();

                // Sort vans largest-first to minimise the total number of vans (and fixed costs) used
                List<Van> sortedVans = new List<Van>(dataset.Vans);
                sortedVans.Sort((a, b) => b.MaxWeightKg.CompareTo(a.MaxWeightKg));

                Depot depot = dataset.Depot;

                // Pass 1: Build nearest-neighbour routes while staying within weight AND shift limits
                foreach (Van van in sortedVans)
                {
                    if (remainingParcels.Count == 0)
                    {
                        break;
                    }

                    Route route = new Route { VanId = van.Id };
                    double currentX = depot.X;
                    double currentY = depot.Y;
                    double currentWeight = 0.0;
                    double currentTime = 0.0;

                    while (remainingParcels.Count > 0)
                    {
                        Parcel? bestParcel = FindNearestValidParcel(
                            remainingParcels,
                            currentX,
                            currentY,
                            currentWeight,
                            currentTime,
                            van,
                            depot
                        );

                        // No remaining parcel fits within both weight and shift limits for this van
                        if (bestParcel == null)
                        {
                            break;
                        }

                        double travelDist = GetDistance(currentX, currentY, bestParcel.X, bestParcel.Y);
                        currentTime += (travelDist / depot.SpeedKmPerMin) + bestParcel.ServiceTimeMin;
                        currentWeight += bestParcel.WeightKg;
                        currentX = bestParcel.X;
                        currentY = bestParcel.Y;

                        route.ParcelIds.Add(bestParcel.Id);
                        remainingParcels.Remove(bestParcel);
                    }

                    vanWeights[van.Id] = currentWeight;
                    routesByVan[van.Id] = route;

                    if (route.ParcelIds.Count > 0)
                    {
                        routes.Add(route);
                    }
                }

                // Pass 2 (Safety Net): Assign any leftover parcels by weight only.
                // Overtime is a soft penalty, whereas an undelivered parcel is an INVALID submission.
                foreach (Parcel parcel in remainingParcels)
                {
                    bool placed = false;

                    foreach (Van van in sortedVans)
                    {
                        double currentWeight = vanWeights.ContainsKey(van.Id) ? vanWeights[van.Id] : 0.0;

                        if (currentWeight + parcel.WeightKg <= van.MaxWeightKg)
                        {
                            if (!routesByVan.ContainsKey(van.Id))
                            {
                                routesByVan[van.Id] = new Route { VanId = van.Id };
                            }

                            Route route = routesByVan[van.Id];
                            if (route.ParcelIds.Count == 0)
                            {
                                routes.Add(route);
                            }

                            route.ParcelIds.Add(parcel.Id);
                            vanWeights[van.Id] = currentWeight + parcel.WeightKg;
                            placed = true;
                            break;
                        }
                    }

                    if (!placed)
                    {
                        Console.WriteLine($"Warning: Could not fit parcel {parcel.Id} into any van.");
                    }
                }

                return routes;
            }

            private Parcel? FindNearestValidParcel(
                List<Parcel> candidates,
                double currentX,
                double currentY,
                double currentWeight,
                double currentTime,
                Van van,
                Depot depot)
            {
                Parcel? nearest = null;
                double shortestDistance = double.MaxValue;

                foreach (Parcel parcel in candidates)
                {
                    // Hard constraint: van weight limit
                    if (currentWeight + parcel.WeightKg > van.MaxWeightKg)
                    {
                        continue;
                    }

                    // Soft constraint check: can we deliver this parcel AND still return before shift end?
                    double distToParcel = GetDistance(currentX, currentY, parcel.X, parcel.Y);
                    double distBackToDepot = GetDistance(parcel.X, parcel.Y, depot.X, depot.Y);

                    double projectedTime = currentTime
                        + (distToParcel / depot.SpeedKmPerMin)
                        + parcel.ServiceTimeMin
                        + (distBackToDepot / depot.SpeedKmPerMin);

                    if (projectedTime > depot.MaxShiftMin)
                    {
                        continue;
                    }

                    if (distToParcel < shortestDistance)
                    {
                        shortestDistance = distToParcel;
                        nearest = parcel;
                    }
                }

                return nearest;
            }

            private double GetDistance(double x1, double y1, double x2, double y2)
            {
                double dx = x2 - x1;
                double dy = y2 - y1;
                return Math.Sqrt((dx * dx) + (dy * dy));
            }
        }
    }

}
