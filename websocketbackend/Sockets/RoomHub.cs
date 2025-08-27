using System.ComponentModel.DataAnnotations;
using System.Net.WebSockets;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using websocketbackend.Models;
using websocketbackend.Services;

namespace websocketbackend.Sockets
{
    public class RoomHub : Hub
    {

        private readonly AppDbContext _context;

        public RoomHub(AppDbContext context)
        {
            _context = context;
        }

        public override bool Equals(object obj)
        {
            return base.Equals(obj);
        }

        public override Task OnConnectedAsync()
        {
            return base.OnConnectedAsync();
        }

        public override async Task<Task> OnDisconnectedAsync(Exception exception)
        {

            var acUser = _context.ActiveUsers.Where(x => x.ConnectionId == Context.ConnectionId).FirstOrDefault();


            var mode = _context.Modes.Where(x => x.Name == "Çevrimiçi").FirstOrDefault();

            var us = _context.Users.Where(x => x.Id == acUser.UserId).FirstOrDefault();



            var acUsers = _context.ActiveUsers.Where(x => x.UserId == acUser.UserId).ToList();

            foreach (var item in acUsers)
            {
                _context.ActiveUsers.Remove(item);
            }

            if (us.Password != null)
            {
                us.IsOnline = false;
                if (mode != null && mode.Id != null)
                {
                    us.Bio = "Çevrimdışı";
                }

                _context.Users.Update(us);

            }
            else
            {
                // us.Username = Guid.NewGuid().ToString();

                // us.IsActive = false;

                // _context.Users.Update(us);
                await UserService.DeleteUser(_context, us.Id);
            }

            await _context.SaveChangesAsync();

            await Clients.All.SendAsync("ReturnOffline", "ReturnOffline", acUser.UserId);


            return base.OnDisconnectedAsync(exception);
        }

        public async Task Online(int userId, String ipAddress)
        {

            Console.WriteLine(Context.ConnectionId);

            var setting = _context.Settings.FirstOrDefault();

            var us = _context.Users.Where(x => x.Id == userId).Include(m => m.Rank).FirstOrDefault();

            var olds = _context.ActiveUsers.Where(x => x.Id == userId).ToList();

            foreach (var old in olds)
            {
                _context.ActiveUsers.Remove(old);
            }

            await _context.SaveChangesAsync();

            if (us.CanInvisible == true)
            {
                us.Bio = "Görünmez";
            }
            else
            {
                us.Bio = "Çevrimiçi";
            }

            us.IsOnline = true;

            ActiveUser acUs = new ActiveUser();

            acUs.JoinedVoiceChat = false;
            acUs.UserId = userId;
            acUs.RoomId = setting.RoomId;
            acUs.ConnectionId = Context.ConnectionId;
            acUs.IpAddress = ipAddress;

            _context.ActiveUsers.Add(acUs);

            _context.Users.Update(us);

            await _context.SaveChangesAsync();

            await Clients.All.SendAsync("ReturnOnline", "ReturnOnline", userId, acUs);
        }

        public async Task Offline(int userId)
        {

            var mode = _context.Modes.Where(x => x.Name == "Çevrimiçi").FirstOrDefault();

            var us = _context.Users.Where(x => x.Id == userId).FirstOrDefault();



            var acUsers = _context.ActiveUsers.Where(x => x.UserId == userId).ToList();

            foreach (var item in acUsers)
            {
                _context.ActiveUsers.Remove(item);
            }

            if (us.Password != null)
            {


                us.IsOnline = false;
                // if (mode != null && mode.Id != null)
                // {
                us.Bio = "Çevrimdışı";
                // }
                _context.Users.Update(us);
            }
            else
            {
                // us.Username = Guid.NewGuid().ToString();
                // us.IsActive = false;

                // _context.Users.Update(us);

                Console.WriteLine("KULLANICI SİLİNİYOR");

                await UserService.DeleteUser(_context, us.Id);

                Console.WriteLine("KULLANICI SİLİNDİ 2");
            }


            await _context.SaveChangesAsync();

            await Clients.All.SendAsync("ReturnOffline", "ReturnOffline", userId);
        }

        public async Task JoinRoom(int roomId, int userId)
        {

            var active = _context.ActiveUsers.Where(x => x.UserId == userId).FirstOrDefault();

            active.RoomId = roomId;

            _context.ActiveUsers.Update(active);

            var room = _context.Rooms.Where(x => x.Id == roomId).FirstOrDefault();

            room.ActiveCount = _context.ActiveUsers.Where(x => x.RoomId == room.Id).Count();

            _context.Rooms.Update(room);

            await _context.SaveChangesAsync();

            var user = _context.Users.Where(x => x.Id == userId).Include(m => m.Rank).FirstOrDefault();

            room.ActiveCount = _context.ActiveUsers.Where(x => x.RoomId == roomId).Count();

            var bots = _context.Bots.Where(x => x.RoomId == roomId && x.LoggedOut == false && x.CanSendMessage == true).Include(t => t.User).ToList();

            if (user.Bio != "Görünmez")
            {

                foreach (var bot in bots)
                {
                    await SendRoomMessage(roomId, (int)bot.UserId, bot.WelcomeMessage.Replace("{username}", user.Username), 0, "TEXT");
                }
            }

            await Clients.All.SendAsync("ReturnJoinRoom", "ReturnJoinRoom", roomId, userId, room, user);
        }

        public async Task ExitRoom(int roomId, int userId)
        {

            var activeUsers = _context.ActiveUsers.Where(x => x.UserId == userId).ToList();

            foreach (var item in activeUsers)
            {
                _context.ActiveUsers.Remove(item);

            }
            var room = _context.Rooms.Where(x => x.Id == roomId).FirstOrDefault();

            room.ActiveCount = _context.ActiveUsers.Where(x => x.RoomId == room.Id).Count();

            _context.Rooms.Update(room);

            await _context.SaveChangesAsync();


            var user = _context.Users.Where(x => x.Id == userId).Include(m => m.Rank).FirstOrDefault();

            room.ActiveCount = _context.ActiveUsers.Where(x => x.RoomId == roomId).Count();

            await Clients.All.SendAsync("ReturnExitRoom", "ReturnExitRoom", roomId, userId, room, user);
        }

        public async Task SendRoomMessage(int roomId, int userId, string message, int mainMessageId, string type)
        {

            var badWords = _context.BadWords.ToList();

            foreach (var badWord in badWords)
            {
                if (message.ToLower().Contains(badWord.Key.ToLower()))
                {
                    message = message.ToLower().Replace(badWord.Key.ToLower(), "*****");
                }
            }

            RoomMessage mes = new RoomMessage();

            mes.MainMessageId = mainMessageId;
            mes.Message = message;
            mes.RoomId = roomId;
            mes.UserId = userId;
            mes.Type = type;

            _context.RoomMessages.Add(mes);

            await _context.SaveChangesAsync();

            var user = _context.Users.Where(x => x.Id == userId).Include(m => m.Rank).FirstOrDefault();

            var messageModel = _context.RoomMessages.Where(x => x.Id == mes.Id).Include(t => t.Room).Include(t => t.User).ThenInclude(m => m.Rank).Select(p => new
            {
                CreateTime = p.CreateTime,
                Id = p.Id,
                IsActive = p.IsActive,
                MainMessage = p.MainMessageId != null && p.MainMessageId != 0 ? _context.RoomMessages.Where(x => x.Id == p.MainMessageId).Include(y => y.User).FirstOrDefault() : null,
                MainMessageId = p.MainMessageId,
                Message = p.Message,
                Room = p.Room,
                RoomId = p.RoomId,
                User = p.User,
                UserId = p.UserId,
                Type = p.Type
            }).FirstOrDefault();


            await Clients.All.SendAsync("ReturnSendRoomMessage", "ReturnSendRoomMessage", roomId, userId, messageModel);
        }

        public async Task JoinVoiceChat(int roomId, int userId)
        {

            var activeUser = _context.ActiveUsers.Where(x => x.RoomId == roomId && x.UserId == userId).Include(m => m.User).ThenInclude(y => y.Rank).FirstOrDefault();

            activeUser.JoinedVoiceChat = true;

            _context.ActiveUsers.Update(activeUser);

            await _context.SaveChangesAsync();

            var room = _context.Rooms.Where(x => x.Id == roomId).FirstOrDefault();

            var user = _context.Users.Where(x => x.Id == userId).Include(m => m.Rank).FirstOrDefault();


            await Clients.All.SendAsync("ReturnJoinVoiceChat", "ReturnJoinVoiceChat", roomId, userId, room, user, activeUser);
        }

        public async Task ListenVoiceChat(int roomId, int userId)
        {

            var activeUser = _context.ActiveUsers.Where(x => x.RoomId == roomId && x.UserId == userId).Include(m => m.User).ThenInclude(y => y.Rank).FirstOrDefault();

            activeUser.ListenVoiceChat = true;

            _context.ActiveUsers.Update(activeUser);

            await _context.SaveChangesAsync();

            var room = _context.Rooms.Where(x => x.Id == roomId).FirstOrDefault();

            var user = _context.Users.Where(x => x.Id == userId).Include(m => m.Rank).FirstOrDefault();


            await Clients.All.SendAsync("ReturnListenVoiceChat", "ReturnListenVoiceChat", roomId, userId, room, user, activeUser);
        }

        public async Task UnlistenVoiceChat(int roomId, int userId)
        {

            var activeUser = _context.ActiveUsers.Where(x => x.RoomId == roomId && x.UserId == userId).Include(m => m.User).ThenInclude(y => y.Rank).FirstOrDefault();

            activeUser.ListenVoiceChat = false;

            _context.ActiveUsers.Update(activeUser);

            await _context.SaveChangesAsync();

            var room = _context.Rooms.Where(x => x.Id == roomId).FirstOrDefault();

            var user = _context.Users.Where(x => x.Id == userId).Include(m => m.Rank).FirstOrDefault();


            await Clients.All.SendAsync("ReturnUnlistenVoiceChat", "ReturnUnlistenVoiceChat", roomId, userId, room, user, activeUser);
        }

        public async Task ExitVoiceChat(int roomId, int userId)
        {

            var activeUser = _context.ActiveUsers.Where(x => x.RoomId == roomId && x.UserId == userId).Include(m => m.User).ThenInclude(y => y.Rank).FirstOrDefault();

            activeUser.JoinedVoiceChat = false;

            _context.ActiveUsers.Update(activeUser);

            await _context.SaveChangesAsync();

            var room = _context.Rooms.Where(x => x.Id == roomId).FirstOrDefault();

            var user = _context.Users.Where(x => x.Id == userId).Include(m => m.Rank).FirstOrDefault();


            await Clients.All.SendAsync("ReturnExitVoiceChat", "ReturnExitVoiceChat", roomId, userId, room, user, activeUser);
        }

        public async Task SendPrivateMessage(int userId, int secondUserId, string message, bool isFile)
        {

            var chat = _context.PrivateChats.Where(x => (x.UserId == userId && x.SecondUserId == secondUserId) || (x.UserId == secondUserId && x.SecondUserId == userId)).FirstOrDefault();

            var badWords = _context.BadWords.ToList();

            foreach (var badWord in badWords)
            {
                if (message.ToLower().Contains(badWord.Key.ToLower()))
                {
                    message = message.ToLower().Replace(badWord.Key.ToLower(), "*****");
                }
            }

            if (chat != null && chat.Id != null)
            {
                _context.PrivateMessages.Add(new PrivateMessage
                {
                    IsSeen = false,
                    Message = message,
                    PrivateChatId = chat.Id,
                    UserId = userId,
                    IsFile = isFile
                });

                chat.LastMessage = message;
                chat.LastMessageFile = isFile;
                chat.LastMessageDate = DateTime.Now;
                chat.LastMessageSeen = false;
                chat.LastMessageUserId = userId;
                chat.IsActive = true;

                _context.PrivateChats.Update(chat);
            }
            else
            {

                chat = new PrivateChat
                {
                    LastMessage = message,
                    LastMessageDate = DateTime.Now,
                    SecondUserId = secondUserId,
                    UserId = userId,
                    LastMessageFile = isFile,
                    LastMessageSeen = false,
                    LastMessageUserId = userId,
                    IsActive = true
                };


                _context.PrivateChats.Add(chat);

                await _context.SaveChangesAsync();

                _context.PrivateMessages.Add(new PrivateMessage
                {
                    IsSeen = false,
                    Message = message,
                    PrivateChatId = chat.Id,
                    UserId = userId,
                    IsFile = isFile
                });

            }

            await _context.SaveChangesAsync();


            await Clients.All.SendAsync("ReturnSendPrivateMessage", "ReturnSendPrivateMessage", userId, secondUserId, message, chat.Id, isFile);
        }

        public async Task ReadMessage(int userId, int chatId)
        {

            var chat = _context.PrivateChats.Where(x => x.Id == chatId).FirstOrDefault();

            chat.LastMessageSeen = true;

            _context.PrivateChats.Update(chat);

            await _context.SaveChangesAsync();

            await Clients.All.SendAsync("ReturnReadMessage", "ReturnReadMessage", userId, chatId);
        }


        public async Task BanUser(int userId, int secondUserId)
        {

            var us = _context.Users.Where(x => x.Id == secondUserId).FirstOrDefault();

            us.Banned = true;
            us.BannerId = userId;
            us.BannerUsername = _context.Users.Where(x => x.Id == userId).FirstOrDefault().Username;


            _context.Users.Update(us);

            var ip = _context.LoginLogs.Where(x => x.UserId == secondUserId).OrderByDescending(p => p.Id).FirstOrDefault().IpAddress;

            BannedAddress adres = new BannedAddress();

            adres.IpAddress = ip;

            _context.BannedAddresses.Add(adres);

            await _context.SaveChangesAsync();

            await Clients.All.SendAsync("ReturnAdminInfo", "ReturnAdminInfo", us.BannerUsername + " isimli yönetici " + us.Username + " isimli kullanıcıyı banladı.");

            await Clients.All.SendAsync("ReturnBanUser", "ReturnBanUser", userId, secondUserId);
        }

        public async Task ClearRoomChat(int roomId, int userId)
        {

            var user = _context.Users.Where(x => x.Id == userId).Include(m => m.Rank).FirstOrDefault();

            var room = _context.Rooms.Where(x => x.Id == roomId).FirstOrDefault();

            await Clients.All.SendAsync("ReturnAdminInfo", "ReturnAdminInfo", user.Username + " isimli  yönetici " + room.Name + " isimli odanın sohbetini temizledi.");

            await Clients.All.SendAsync("ReturnClearRoomChat", "ReturnClearRoomChat", roomId, user);
        }

        public async Task InviteRoom(int roomId, int userId, int secondUserId)
        {

            var room = _context.Rooms.Where(x => x.Id == roomId).FirstOrDefault();

            var user = _context.Users.Where(x => x.Id == userId).Include(m => m.Rank).FirstOrDefault();

            var secondUser = _context.Users.Where(x => x.Id == secondUserId).Include(m => m.Rank).FirstOrDefault();

            await Clients.All.SendAsync("ReturnInviteRoom", "ReturnInviteRoom", roomId, userId, secondUserId, room, user, secondUser);
        }

        public async Task KickUserFromRoom(int userId, int secondUserId)
        {

            var user = _context.Users.Where(x => x.Id == userId).Include(m => m.Rank).FirstOrDefault();

            var secondUser = _context.Users.Where(x => x.Id == secondUserId).Include(m => m.Rank).FirstOrDefault();

            await Clients.All.SendAsync("ReturnAdminInfo", "ReturnAdminInfo", user.Username + " isimli yönetici " + secondUser.Username + " isimli kullanıcıyı odadan attı.");

            await Clients.All.SendAsync("ReturnKickUserFromRoom", "ReturnKickUserFromRoom", userId, secondUserId, user, secondUser);
        }

        public async Task KickUserFromSystem(int userId, int secondUserId)
        {

            var user = _context.Users.Where(x => x.Id == userId).Include(m => m.Rank).FirstOrDefault();

            var secondUser = _context.Users.Where(x => x.Id == secondUserId).Include(m => m.Rank).FirstOrDefault();

            await Clients.All.SendAsync("ReturnAdminInfo", "ReturnAdminInfo", user.Username + " isimli yönetici " + secondUser.Username + " isimli kullanıcıyı sistemden attı.");

            await Clients.All.SendAsync("ReturnKickUserFromSystem", "ReturnKickUserFromSystem", userId, secondUserId, user, secondUser);
        }


        public async Task MoveUser(int userId, int secondUserId, int roomId)
        {

            var user = _context.Users.Where(x => x.Id == userId).Include(m => m.Rank).FirstOrDefault();

            var secondUser = _context.Users.Where(x => x.Id == secondUserId).Include(m => m.Rank).FirstOrDefault();

            var room = _context.Rooms.Where(x => x.Id == roomId).FirstOrDefault();

            await Clients.All.SendAsync("ReturnAdminInfo", "ReturnAdminInfo", user.Username + " isimli yönetici " + secondUser.Username + " isimli kullanıcıyı " + room.Name + " isimli odaya taşıdı.");

            await Clients.All.SendAsync("ReturnMoveUser", "ReturnMoveUser", userId, secondUserId, roomId, user, secondUser);
        }

        public async Task SendAdminMessage(int userId, string who, string message)
        {

            AdminMessage mes = new AdminMessage();

            mes.CreateTime = DateTime.Now;
            mes.IsActive = true;
            mes.Message = message;
            mes.UserId = userId;
            mes.Who = who;

            _context.AdminMessages.Add(mes);

            var user = _context.Users.Where(x => x.Id == userId).Include(m => m.Rank).FirstOrDefault();

            await Clients.All.SendAsync("ReturnSendAdminMessage", "ReturnSendAdminMessage", userId, user, who, message);

            await _context.SaveChangesAsync();
        }

        public async Task RaiseHand(int userId)
        {

            int lastCount = 0;

            var lastRaised = _context.ActiveUsers.Where(x => x.HandNumber != null).OrderByDescending(x => x.HandNumber).FirstOrDefault();

            if (lastRaised != null && lastRaised.Id != null && lastRaised.HandNumber != null)
            {
                lastCount = (int)lastRaised.HandNumber;
            }




            var activeUser = _context.ActiveUsers.Where(x => x.UserId == userId).Include(x => x.User).ThenInclude(y => y.Rank).FirstOrDefault();

            if (activeUser.HandNumber != null)
            {


                activeUser.HandNumber = null;

            }
            else
            {
                activeUser.HandNumber = lastCount + 1;
            }

            _context.ActiveUsers.Update(activeUser);


            await Clients.All.SendAsync("ReturnRaiseHand", "ReturnRaiseHand", userId, activeUser);

            await _context.SaveChangesAsync();
        }

        public async Task ChangeMode(int userId, String mode)
        {

            var user = _context.Users.Where(x => x.Id == userId).Include(m => m.Rank).FirstOrDefault();

            if (mode == "Görünmez")
            {
                if (user.Rank.CanInvisible == true)
                {
                    user.Bio = mode;

                }
            }
            else
            {
                user.Bio = mode;


            }

            _context.Users.Update(user);

            await _context.SaveChangesAsync();

            var acUser = _context.ActiveUsers.Where(x => x.UserId == userId).Include(m => m.User).ThenInclude(p => p.Rank).FirstOrDefault();

            if (user.Bio != "Görünmez")
            {
                var bots = _context.Bots.Where(x => x.RoomId == acUser.RoomId && x.LoggedOut == false && x.CanSendMessage == true).Include(t => t.User).ToList();

                foreach (var bot in bots)
                {
                    await SendRoomMessage((int)acUser.RoomId, (int)bot.UserId, bot.WelcomeMessage.Replace("{username}", user.Username), 0, "TEXT");
                }
            }

            await Clients.All.SendAsync("ReturnChangeMode", "ReturnChangeMode", userId, acUser, mode);
        }

        public async Task AdminInfo(String process)
        {

            await Clients.All.SendAsync("ReturnAdminInfo", "ReturnAdminInfo", process);
        }

        public async Task MuteUser(int adminId, int roomId, int userId)
        {

            MutedUser mute = new MutedUser();

            mute.CreateTime = DateTime.Now;
            mute.RoomId = roomId;
            mute.UserId = userId;

            _context.MutedUsers.Add(mute);

            await _context.SaveChangesAsync();

            var admin = _context.Users.Where(x => x.Id == adminId).FirstOrDefault();

            var user = _context.Users.Where(x => x.Id == userId).FirstOrDefault();

            var room = _context.Rooms.Where(x => x.Id == roomId).FirstOrDefault();

            await Clients.All.SendAsync("ReturnAdminInfo", "ReturnAdminInfo", admin.Username + " isimli yönetici " + user.Username + " isimli kullanıcıyı " + room.Name + " isimli odada susturdu.");

            await Clients.All.SendAsync("ReturnMuteUser", "ReturnMuteUser", adminId, roomId, userId);
        }

        public async Task UnmuteUser(int adminId, int roomId, int userId)
        {

            var mute = _context.MutedUsers.Where(x => x.RoomId == roomId && x.UserId == userId).ToList();

            for (int i = 0; i < mute.Count(); i++)
            {
                _context.MutedUsers.Remove(mute[i]);

            }


            await _context.SaveChangesAsync();

            var admin = _context.Users.Where(x => x.Id == adminId).FirstOrDefault();

            var user = _context.Users.Where(x => x.Id == userId).FirstOrDefault();

            var room = _context.Rooms.Where(x => x.Id == roomId).FirstOrDefault();

            await Clients.All.SendAsync("ReturnAdminInfo", "ReturnAdminInfo", admin.Username + " isimli yönetici " + user.Username + " isimli kullanıcının " + room.Name + " isimli odada susturmasını kaldırdı.");

            await Clients.All.SendAsync("ReturnAllmuteUser", "ReturnMuteUser", adminId, roomId, userId);
        }

        public async Task AllMuteUser(int adminId, int userId)
        {

            var rooms = _context.Rooms.Where(x => x.IsActive == true).ToList();

            for (int i = 0; i < rooms.Count(); i++)
            {
                MutedUser mute = new MutedUser();

                mute.CreateTime = DateTime.Now;
                mute.RoomId = rooms[i].Id;
                mute.UserId = userId;

                _context.MutedUsers.Add(mute);

            }

            await _context.SaveChangesAsync();


            var admin = _context.Users.Where(x => x.Id == adminId).FirstOrDefault();

            var user = _context.Users.Where(x => x.Id == userId).FirstOrDefault();

            await Clients.All.SendAsync("ReturnAdminInfo", "ReturnAdminInfo", admin.Username + " isimli yönetici " + user.Username + " isimli kullanıcıyı tüm odalarda susturdu.");

            await Clients.All.SendAsync("ReturnAllMuteUser", "ReturnAllMuteUser", adminId, userId);
        }

        public async Task AllUnmuteUser(int adminId, int userId)
        {

            var mutes = _context.MutedUsers.Where(x => x.UserId == userId).ToList();

            for (int i = 0; i < mutes.Count(); i++)
            {

                _context.MutedUsers.Remove(mutes[i]);

            }

            await _context.SaveChangesAsync();


            var admin = _context.Users.Where(x => x.Id == adminId).FirstOrDefault();

            var user = _context.Users.Where(x => x.Id == userId).FirstOrDefault();

            await Clients.All.SendAsync("ReturnAdminInfo", "ReturnAdminInfo", admin.Username + " isimli yönetici " + user.Username + " isimli kullanıcıyı tüm odalardan susturmasını kaldırdı.");

            await Clients.All.SendAsync("ReturnAllUnmuteUser", "ReturnAllUnmuteUser", adminId, userId);
        }

    }
}
