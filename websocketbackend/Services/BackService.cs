using System.ComponentModel.DataAnnotations;
using System.IO.Compression;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using websocketbackend.Models;
using websocketbackend.Sockets;

namespace websocketbackend.Services
{
    public class BackService
    {
        private static readonly AppDbContext _context;

        private static IHubContext<RoomHub> _hub;

        public BackService(AppDbContext context, IHubContext<RoomHub> hub)
        {
            // _context = context;
            _hub = hub;
        }

        public static async Task ChangeBotMode(List<Bot> bots)
        {

            Random rnd = new Random();


            var modes = _context.Modes.ToList();

            foreach (var bot in bots)
            {

                // var mode = modes[rnd.Next(modes.Count)].Name;
                var mode = modes.OrderBy(r => Guid.NewGuid()).FirstOrDefault().Name;

                // var user = _context.Users.Where(x => x.Id == bot.UserId).Include(m => m.Rank).FirstOrDefault();

                if (mode == "Görünmez")
                {
                    if (bot.User.Rank.CanInvisible == true)
                    {
                        bot.User.Bio = mode;

                    }
                }
                else
                {
                    bot.User.Bio = mode;
                }

                _context.Users.Update(bot.User);

                await _context.SaveChangesAsync();

                var acUser = _context.ActiveUsers.Where(x => x.UserId == bot.User.Id).Include(m => m.User).ThenInclude(p => p.Rank).FirstOrDefault();

                await _hub.Clients.All.SendAsync("ReturnChangeMode", "ReturnChangeMode", bot.UserId, acUser, mode);

            }


        }
        public static async Task ChangeBotRoom(List<Bot> bots)
        {

            Random rnd = new Random();


            var rooms = _context.Rooms.Where(x => x.ChatOpen == true && x.Password == null && x.CanGuestsLogin == true).ToList();

            foreach (var bot in bots)
            {

                var roomId = rooms.OrderBy(r => Guid.NewGuid()).FirstOrDefault().Id;

                var active = _context.ActiveUsers.Where(x => x.UserId == bot.UserId).FirstOrDefault();

                if (active != null && active.Id != null)
                {
                    active.RoomId = roomId;

                    _context.ActiveUsers.Update(active);

                    var room = _context.Rooms.Where(x => x.Id == roomId).FirstOrDefault();

                    room.ActiveCount = _context.ActiveUsers.Where(x => x.RoomId == room.Id).Count();

                    _context.Rooms.Update(room);

                    await _context.SaveChangesAsync();

                    room.ActiveCount = _context.ActiveUsers.Where(x => x.RoomId == roomId).Count();


                    await _hub.Clients.All.SendAsync("ReturnJoinRoom", "ReturnJoinRoom", roomId, bot.UserId, room, bot.User);

                }
                else
                {
                    var setting = _context.Settings.FirstOrDefault();

                    bot.User.Bio = "Çevrimiçi";

                    bot.User.IsOnline = true;

                    ActiveUser acUs = new ActiveUser();

                    acUs.JoinedVoiceChat = false;
                    acUs.UserId = (int)bot.UserId;
                    acUs.RoomId = setting.RoomId;
                    // acUs.ConnectionId = Context.ConnectionId;

                    _context.ActiveUsers.Add(acUs);

                    // _context.Users.Update(bot.User);

                    await _context.SaveChangesAsync();

                    await _hub.Clients.All.SendAsync("ReturnOnline", "ReturnOnline", bot.UserId, acUs);
                }



            }

        }
        public static async Task LoginOutBot(List<Bot> bots)
        {

            foreach (var bot in bots)
            {
                if (bot.LoggedOut == true)
                {
                    // ! Giriş Yap
                    var setting = _context.Settings.FirstOrDefault();

                    // var us = _context.Users.Where(x => x.Id == bot.UserId).Include(m => m.Rank).FirstOrDefault();

                    var olds = _context.ActiveUsers.Where(x => x.Id == bot.UserId).ToList();

                    foreach (var old in olds)
                    {
                        _context.ActiveUsers.Remove(old);
                    }

                    await _context.SaveChangesAsync();

                    if (bot.User.CanInvisible == true)
                    {
                        bot.User.Bio = "Görünmez";
                    }
                    else
                    {
                        bot.User.Bio = "Çevrimiçi";
                    }

                    bot.User.IsOnline = true;

                    ActiveUser acUs = new ActiveUser();

                    acUs.JoinedVoiceChat = false;
                    acUs.UserId = (int)bot.UserId;
                    acUs.RoomId = setting.RoomId;

                    _context.ActiveUsers.Add(acUs);

                    _context.Users.Update(bot.User);

                    await _context.SaveChangesAsync();

                    await _hub.Clients.All.SendAsync("ReturnOnline", "ReturnOnline", bot.UserId, acUs);
                }
                else
                {
                    // ! Çıkış Yap

                    var mode = _context.Modes.Where(x => x.Name == "Çevrimiçi").FirstOrDefault();

                    // var us = _context.Users.Where(x => x.Id == bot.UserId).FirstOrDefault();



                    var acUsers = _context.ActiveUsers.Where(x => x.UserId == bot.UserId).ToList();

                    foreach (var item in acUsers)
                    {
                        _context.ActiveUsers.Remove(item);
                    }

                    if (bot.User.Password != null)
                    {


                        bot.User.IsOnline = false;
                        // if (mode != null && mode.Id != null)
                        // {
                        bot.User.Bio = "Çevrimdışı";
                        // }
                        _context.Users.Update(bot.User);
                    }
                    else
                    {
                        // us.Username = Guid.NewGuid().ToString();
                        // us.IsActive = false;

                        // _context.Users.Update(us);

                        Console.WriteLine("KULLANICI SİLİNİYOR");

                        await UserService.DeleteUser(_context, bot.User.Id);

                        Console.WriteLine("KULLANICI SİLİNDİ 2");
                    }


                    await _context.SaveChangesAsync();

                    await _hub.Clients.All.SendAsync("ReturnOffline", "ReturnOffline", bot.UserId);
                }
            }

        }


    }
}
