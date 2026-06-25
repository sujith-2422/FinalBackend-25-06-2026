using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore.Internal;
using System.Net.Http.Json;
using VehicleService.DTOs;
using VehicleService.Models;
using VehicleService.Repository;

namespace VehicleService.Services
{
    public class VehiclesService
    {
        private readonly VehicleRepository _repository;
        private readonly IHttpClientFactory _clientfactory;

        public VehiclesService(VehicleRepository repository, IHttpClientFactory clientfactory)
        {
            _repository = repository;
            _clientfactory = clientfactory;
        }


        //public async Task<bool> ProcessA(Vehicle v)
        //{
        //    var clientB = _clientfactory.CreateClient("ServiceB");
        //    var clientC = _clientfactory.CreateClient("ServiceC");
        //    var res = await clientB.GetAsync($"api/Master/{v.VType}");
        //    Console.WriteLine($"---> Service B (Master) Response Code: {res.StatusCode}");

        //    if (!res.IsSuccessStatusCode) {
        //        string masterErrorMsg = await res.Content.ReadAsStringAsync();
        //        Console.WriteLine($"---> Service B Error Body Output: {masterErrorMsg}");
        //        return false;
        //    }


        //     var sbd = await res.Content.ReadFromJsonAsync<MasterDTO>();

        //    var payloadforServiceC = new ScheduleServiceDTO
        //    {
        //        ServiceId = "TEMP",
        //        RegId = v.RegId,
        //        Type = sbd.Type,
        //        Model = v.Model,
        //        NameOfService = sbd.NameOfService,
        //        Description = sbd.Description,
        //        ScheduleDate = DateTime.Now,
        //        Kilometer = v.Kilo,
        //        Status = "Assigned",
        //        LastServiceDate = v.LastServiceDate,
        //        ScheduledDate = DateTime.Now,





        //    };

        //    var resC = await clientC.PostAsJsonAsync("ServiceSchedule/insert",payloadforServiceC);
        //    Console.WriteLine($"---> DEBUG: Outgoing Payload Kilometer Integer Value is: {payloadforServiceC.Kilometer}");
        //    Console.WriteLine($"---> Service C (Schedule) Response Code: {resC.StatusCode}");
        //    if (!resC.IsSuccessStatusCode)
        //    {
        //        string errorResponse = await resC.Content.ReadAsStringAsync();
        //        Console.WriteLine($"---> Service C Rejection Details: {errorResponse}");
        //    }
        //    return resC.IsSuccessStatusCode;
        //}



        // 🚀 THE FIX: Added string jwtToken parameter to accept the authorization token
        // Optional, if you switch to ILogger later

        //public async Task<bool> ProcessA(Vehicle v, string jwtToken)
        //{
        //    // 1. Initialize our named HTTP Clients configured in Program.cs
        //    var clientB = _clientfactory.CreateClient("ServiceB");
        //    var clientC = _clientfactory.CreateClient("ServiceC");

        //    Console.WriteLine($"---> SERVICE PROCESS_A RECEIVED TOKEN STRING: {(!string.IsNullOrEmpty(jwtToken) ? "Token Present" : "Token NULL/Empty")}");

        //    // 2. Format and Attach the Authorization Bearer Token securely
        //    if (!string.IsNullOrEmpty(jwtToken))
        //    {
        //        // Clean out any duplicate or sloppy "Bearer " text prefixes if passed from headers
        //        string cleanToken = jwtToken.Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase).Trim();

        //        // Assign cleanly via the strongly-typed AuthenticationHeaderValue interface
        //        var authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", cleanToken);
        //        clientB.DefaultRequestHeaders.Authorization = authHeader;
        //        clientC.DefaultRequestHeaders.Authorization = authHeader;

        //        Console.WriteLine($"---> ATTACHED CLEANED TOKEN TO OUTGOING HEADERS.");
        //    }
        //    else
        //    {
        //        Console.WriteLine("---> WARNING: Processing downstream calls without an authorization token!");
        //    }

        //    try
        //    {
        //        // ==========================================
        //        // STEP 1: Fetch Master Details from Service B
        //        // ==========================================
        //        Console.WriteLine($"---> Sending HTTP GET to Service B: api/Master/{v.VType}");
        //        //   

        //        var resB = await clientB.GetAsync($"api/Master/{v.VType}");
        //        if (!resB.IsSuccessStatusCode) return false;

        //        // Deserialize into a List
        //        var masterList = await resB.Content.ReadFromJsonAsync<List<MasterDTO>>();

        //        if (masterList == null || !masterList.Any())
        //        {
        //            Console.WriteLine("---> Error: Service B returned no records.");
        //            return false;
        //        }

        //        // 2. Prepare tasks for parallel processing
        //        var tasks = masterList.Select(async masterRecord =>
        //        {
        //            // Map each master record to a payload
        //            var payloadForServiceC = new ScheduleServiceDTO
        //            {
        //                RegId = v.RegId,
        //                Type = v.VType,
        //                Model = v.Model,
        //                Kilometer = v.Kilo,
        //                LastServiceDate = v.LastServiceDate ?? DateTime.Now,
        //                ScheduledDate = DateTime.Now,
        //                Status = "Upcoming",
        //                NameOfService = masterRecord.NameOfService,
        //                Description = $"Automated cycle: {masterRecord.Description}"
        //            };

        //            // Post to Service C
        //            var response = await clientC.PostAsJsonAsync("ServiceSchedule/insert", payloadForServiceC);

        //            if (!response.IsSuccessStatusCode)
        //            {
        //                var error = await response.Content.ReadAsStringAsync();
        //                throw new Exception($"Failed to schedule {masterRecord.NameOfService}: {error}");
        //            }
        //            return true;
        //        });

        //        // 3. Execute all requests
        //        try
        //        {
        //            await Task.WhenAll(tasks);
        //            Console.WriteLine("---> SUCCESS: All service schedules created.");
        //            return true;
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine($"---> Pipeline failed: {ex.Message}");
        //            return false;
        //        }

        //}



        public async Task<bool> ProcessA(Vehicle v, string jwtToken)
        {
            var clientB = _clientfactory.CreateClient("ServiceB");
            var clientC = _clientfactory.CreateClient("ServiceC");

            // 1. Securely attach the Token
            if (!string.IsNullOrEmpty(jwtToken))
            {
                string cleanToken = jwtToken.Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase).Trim();
                clientB.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", cleanToken);
                clientC.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", cleanToken);
            }

            try
            {
                // 2. Fetch Master Details as a List
                var resB = await clientB.GetAsync($"api/Master/{v.VType}");
                if (!resB.IsSuccessStatusCode)
                {
                    Console.WriteLine($"---> CRITICAL: Service B failed with status {resB.StatusCode}");
                    return false;
                }

                var masterList = await resB.Content.ReadFromJsonAsync<List<MasterDTO>>();

                if (masterList == null || !masterList.Any())
                {
                    Console.WriteLine("---> WARNING: No master records found for this type.");
                    return false;
                }

                // 3. Process each record from Service B to create payloads for Service C
                foreach (var masterRecord in masterList)
                {
                    var payloadForServiceC = new ScheduleServiceDTO
                    {
                        RegId = v.RegId,
                        Type = v.VType,
                        Model = v.Model,
                        Kilometer = v.Kilo,
                        LastServiceDate = v.LastServiceDate ?? DateTime.Now,
                        ScheduledDate = DateTime.Now,
                        Status = "Upcoming",
                        NameOfService = masterRecord.NameOfService ?? "Standard Maintenance",
                        Description = $"Automated cycle: {masterRecord.Description ?? "Normal"}"
                    };

                    // 4. Send to Service C
                    var resC = await clientC.PostAsJsonAsync("ServiceSchedule/insert", payloadForServiceC);

                    if (!resC.IsSuccessStatusCode)
                    {
                        var errorC = await resC.Content.ReadAsStringAsync();
                        Console.WriteLine($"---> FAILED to schedule {masterRecord.NameOfService}: {errorC}");
                        // Depending on requirements, you might return false here or continue
                        return false;
                    }

                    Console.WriteLine($"---> SUCCESS: Scheduled {masterRecord.NameOfService} for {v.RegId}");
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"---> UNEXPECTED EXCEPTION: {ex.Message}");
                return false;
            }
        }



        public async Task<Vehicle> UpdateOdometer(string RegId,int Kilometer)
        {
            var k = await _repository.UpdateOdometer(RegId,Kilometer);
            return k;
        }
        public async Task<IEnumerable<Vehicle>> GetAllVehiclesAsync()
        {
            return await _repository.GetAllVehiclesAsync();
        }

        public async Task<Vehicle?> GetVehicleByRegistrationIdAsync(string registrationId)
        {
            if (string.IsNullOrWhiteSpace(registrationId))
            {
                return null;
            }
            return await _repository.GetVehicleByRegistrationIdAsync(registrationId);
        }

        public async Task<Vehicle?> GetVehicleByChasisNumberAsync(string chasisNumber)
        {
            if (string.IsNullOrWhiteSpace(chasisNumber) || chasisNumber.Length != 17)
            {
                return null;
            }

            return await _repository.GetVehicleByChasisNumberAsync(chasisNumber);
        }

        public async Task<Vehicle?> AddVehicleAsync(Vehicle vehicle)
        {
            if (vehicle == null )
            {
                return null;
            }

            // Check if registration ID already exists
            if (await _repository.RegistrationIdExistsAsync(vehicle.RegId))
            {
                return null;
            }

            // Check if chasis number already exists
            if (await _repository.ChasisNumberExistsAsync(vehicle.ChasisNumber))
            {
                return null;
            }

            return await _repository.AddVehicleAsync(vehicle);
        }

        public async Task<Vehicle?> UpdateVehicleAsync(string registrationId, Vehicle vehicle)
        {
            if (vehicle == null || registrationId != vehicle.RegId || !IsValidVehicle(vehicle))
            {
                return null;
            }

            // Check if vehicle exists
            var existingVehicle = await _repository.GetVehicleByRegistrationIdAsync(registrationId);
            if (existingVehicle == null)
            {
                return null;
            }

            // Check if chasis number is being changed and if it already exists
            if (existingVehicle.ChasisNumber != vehicle.ChasisNumber)
            {
                if (await _repository.ChasisNumberExistsAsync(vehicle.ChasisNumber))
                {
                    return null;
                }
            }

            return await _repository.UpdateVehicleAsync(registrationId, vehicle);
        }

        public async Task<bool> DeleteVehicleAsync(string registrationId)
        {
            var vehicle = await _repository.GetVehicleByRegistrationIdAsync(registrationId);
            if (vehicle == null)
            {
                return false;
            }

            return await _repository.DeleteVehicleAsync(registrationId);
        }

        public async Task<bool> RegistrationIdExistsAsync(string registrationId)
        {
            if (string.IsNullOrWhiteSpace(registrationId))
            {
                return false;
            }
            return await _repository.RegistrationIdExistsAsync(registrationId);
        }

        public async Task<bool> ChasisNumberExistsAsync(string chasisNumber)
        {
            if (string.IsNullOrWhiteSpace(chasisNumber))
            {
                return false;
            }

            return await _repository.ChasisNumberExistsAsync(chasisNumber);
        }

        private bool IsValidVehicle(Vehicle vehicle)
        {
            if (string.IsNullOrWhiteSpace(vehicle.RegId))
                return false;

            if (string.IsNullOrWhiteSpace(vehicle.VType))
                return false;

            if (string.IsNullOrWhiteSpace(vehicle.Make))
                return false;

            if (string.IsNullOrWhiteSpace(vehicle.Model))
                return false;

            if (vehicle.ManufactureYear <= 0 || vehicle.ManufactureYear > DateTime.Now.Year + 1)
                return false;

            if (string.IsNullOrWhiteSpace(vehicle.ChasisNumber) || vehicle.ChasisNumber.Length != 17)
                return false;

            if (vehicle.PermitEndDate <= DateTime.Now)
                return false;

            if (vehicle.PollutionCheckDate < DateTime.Now.AddYears(-1))
                return false;

            if (vehicle.InsuranceEndDate <= DateTime.Now)
                return false;

            return true;
        }
    }
}
