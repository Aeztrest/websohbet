using System.ComponentModel.DataAnnotations;
using System.IO.Compression;
using Microsoft.AspNetCore.SignalR;
using websocketbackend.Models;
using websocketbackend.Sockets;

namespace websocketbackend.Services
{
    public class UserService
    {

        public static async Task DeleteUser(AppDbContext _context, int userId)
        {
            var bots = _context.Bots.Where(x => x.UserId == userId).ToList();

            foreach (var bot in bots)
            {
                _context.Bots.Remove(bot);
            }

            var activeUsers = _context.ActiveUsers.Where(x => x.UserId == userId).ToList();

            foreach (var activeUser in activeUsers)
            {
                _context.ActiveUsers.Remove(activeUser);
            }

            var blockedUsers = _context.BlockedUsers.Where(x => x.UserId == userId || x.SecondUserId == userId).ToList();

            foreach (var blockedUser in blockedUsers)
            {
                _context.BlockedUsers.Remove(blockedUser);
            }

            var favoriteRooms = _context.FavoriteRooms.Where(x => x.UserId == userId).ToList();


            foreach (var favoriteRoom in favoriteRooms)
            {
                _context.FavoriteRooms.Remove(favoriteRoom);
            }

            var favoriteUsers = _context.FavoriteUsers.Where(x => x.UserId == userId).ToList();


            foreach (var favoriteUser in favoriteUsers)
            {
                _context.FavoriteUsers.Remove(favoriteUser);
            }

            var loginLogs = _context.LoginLogs.Where(x => x.UserId == userId).ToList();


            foreach (var loginLog in loginLogs)
            {
                _context.LoginLogs.Remove(loginLog);
            }

            var privateMessages = _context.PrivateMessages.Where(x => x.UserId == userId).ToList();

            foreach (var privateMessage in privateMessages)
            {
                _context.PrivateMessages.Remove(privateMessage);
            }


            var privateChats = _context.PrivateChats.Where(x => x.UserId == userId || x.SecondUserId == userId).ToList();

            foreach (var privateChat in privateChats)
            {

                var messages = _context.PrivateMessages.Where(x => x.PrivateChatId == privateChat.Id).ToList();

                foreach (var message in messages)
                {
                    _context.PrivateMessages.Remove(message);
                }

                _context.PrivateChats.Remove(privateChat);
            }

            var reportMessages = _context.ReportMessages.Where(x => x.UserId == userId).ToList();

            foreach (var reportMessage in reportMessages)
            {
                _context.ReportMessages.Remove(reportMessage);
            }

            var reportUsers = _context.ReportUsers.Where(x => x.UserId == userId || x.SecondUserId == userId).ToList();

            foreach (var reportUser in reportUsers)
            {
                _context.ReportUsers.Remove(reportUser);
            }

            var rooms = _context.Rooms.Where(x => x.UserId == userId).ToList();

            foreach (var room in rooms)
            {
                room.UserId = null;

                _context.Rooms.Update(room);
            }

            var roomMessages = _context.RoomMessages.Where(x => x.UserId == userId).ToList();

            foreach (var roomMessage in roomMessages)
            {

                _context.RoomMessages.Remove(roomMessage);
            }

            var userComments = _context.UserComments.Where(x => x.UserId == userId || x.SecondUserId == userId).ToList();

            foreach (var userComment in userComments)
            {
                _context.UserComments.Remove(userComment);
            }

            var user = _context.Users.Where(x => x.Id == userId).FirstOrDefault();

            _context.Users.Remove(user);

            await _context.SaveChangesAsync();

            Console.WriteLine("KULLANICI SİLİNDİ 1");

        }

        public static async Task<string> FindChangeOnUpdateUser(AppDbContext _context, IHubContext<RoomHub> _hub, int userId, User user)
        {

                var oldUser = _context.Users.Where(x => x.Id == userId).FirstOrDefault();

                if (oldUser.Username != user.Username)
                {
                    await _hub.Clients.All.SendAsync("ReturnAdminInfo", "ReturnAdminInfo", user.Username + " isimli kullanıcı rumuzunu değiştirdi. Eski rumuz: " + oldUser.Username);
                }
                if (oldUser.Password != user.Password)
                {

                    await _hub.Clients.All.SendAsync("ReturnAdminInfo", "ReturnAdminInfo", user.Username + " isimli kullanıcı şifresini değiştirdi.");
                }
                if (oldUser.Profile != user.Profile)
                {

                    await _hub.Clients.All.SendAsync("ReturnAdminInfo", "ReturnAdminInfo", user.Username + " isimli kullanıcı profil resmini değiştirdi.");
                }

            return "1";
        }


    }
}
