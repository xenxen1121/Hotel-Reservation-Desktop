using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelReservationSystem.Models;
using Newtonsoft.Json;
using System.Net.Http;

namespace HotelReservationSystem.Services
{
    class ApiService
    {
        private readonly string baseUrl = "http://localhost:5000/api/";

        private readonly HttpClient client;

        public ApiService()
        {
            client = new HttpClient();
        }

        // ================= ROOM =================

        public async Task<List<Rooms>> GetRooms()
        {
            var response = await client.GetStringAsync(baseUrl + "Rooms");
            return JsonConvert.DeserializeObject<List<Rooms>>(response);
        }

        public async Task AddRoom(Rooms room)
        {
            var json = JsonConvert.SerializeObject(room);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            await client.PostAsync(baseUrl + "Rooms", content);
        }

        public async Task UpdateRoom(int id, Rooms room)
        {
            var json = JsonConvert.SerializeObject(room);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            await client.PutAsync(baseUrl + "Rooms/" + id, content);
        }

        public async Task DeleteRoom(int id)
        {
            await client.DeleteAsync(baseUrl + "Rooms/" + id);
        }

        // ================= CLIENT =================

        public async Task<List<Client>> GetClients()
        {
            var response = await client.GetStringAsync(baseUrl + "Clients");
            return JsonConvert.DeserializeObject<List<Client>>(response);
        }

        public async Task AddClient(Client clientData)
        {
            var json = JsonConvert.SerializeObject(clientData);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            await client.PostAsync(baseUrl + "Clients", content);
        }

        public async Task UpdateClient(int id, Client clientData)
        {
            var json = JsonConvert.SerializeObject(clientData);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            await client.PutAsync(baseUrl + "Clients/" + id, content);
        }

        public async Task DeleteClient(int id)
        {
            await client.DeleteAsync(baseUrl + "Clients/" + id);
        }

        // ================= RESERVATION =================

        public async Task<List<Reservation>> GetReservations()
        {
            var response = await client.GetStringAsync(baseUrl + "Reservations");
            return JsonConvert.DeserializeObject<List<Reservation>>(response);
        }

        public async Task AddReservation(Reservation reservation)
        {
            var json = JsonConvert.SerializeObject(reservation);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            await client.PostAsync(baseUrl + "Reservations", content);
        }

        public async Task UpdateReservation(int id, Reservation reservation)
        {
            var json = JsonConvert.SerializeObject(reservation);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            await client.PutAsync(baseUrl + "Reservations/" + id, content);
        }

        public async Task DeleteReservation(int id)
        {
            await client.DeleteAsync(baseUrl + "Reservations/" + id);
        }
    }
}
    

