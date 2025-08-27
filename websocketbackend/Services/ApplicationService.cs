// using Microsoft.AspNetCore.SignalR;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.DependencyInjection;
// using Microsoft.Extensions.Hosting;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Linq;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Net.Http;
// using System.Net.Http.Headers;
// using System.Text;
// using System.Threading;
// using System.Threading.Tasks;
// using websocketbackend.Models;
// using websocketbackend.Sockets;

// namespace websocketbackend.Services
// {
//     public interface ICustomServiceStarter
//     {
//         Task StartAsync(CancellationToken token = default);
//     }

//     public class ApplicationService : BackgroundService, ICustomServiceStarter
//     {
//         Task ICustomServiceStarter.StartAsync(CancellationToken token = default) => base.StartAsync(token);

//         private IHubContext<RoomHub> _hub;
//         private readonly IServiceProvider services;

//         public ApplicationService(IServiceProvider services, IHubContext<RoomHub> hubContex)
//         {
//             this.services = services;
//             this._hub = hubContex;
//         }

//         protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//         {
//             while (!stoppingToken.IsCancellationRequested)
//             {

//                 using (var scope = this.services.CreateScope())
//                 {
//                     var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//                     var firstContext = scope.ServiceProvider.GetRequiredService<FirstDbContext>();
//                     var secondContext = scope.ServiceProvider.GetRequiredService<SecondDbContext>();
//                     var thirdContext = scope.ServiceProvider.GetRequiredService<ThirdDbContext>();



//                     // var changingModeBots = context.Bots.Where(x => x.LastChangeModeTime <= DateTime.Now && x.ChangeModeInterval != 0).Include(m => m.User).ThenInclude(y => y.Rank).ToList();
//                     // var changingRoomBots = context.Bots.Where(x => x.LastChangeRoomTime <= DateTime.Now && x.ChangeRoomInterval != 0).Include(m => m.User).ThenInclude(y => y.Rank).ToList();
//                     // var loggingBots = context.Bots.Where(x => x.LastLoginOutTime <= DateTime.Now && x.LoginOutInterval != 0).Include(m => m.User).ThenInclude(y => y.Rank).ToList();

//                     // if (changingModeBots.Count >= 1)
//                     // {
//                     //     await ChangeBotMode(firstContext, changingModeBots);
//                     // }
//                     // if (changingRoomBots.Count >= 1)
//                     // {
//                     //     await ChangeBotRoom(secondContext, changingRoomBots);

//                     // }

//                     // if (loggingBots.Count >= 1)
//                     // {
//                     //     await LoginOutBot(thirdContext, loggingBots);
//                     // }

//                     Console.WriteLine(DateTime.Now.ToLongTimeString() + " ------------------------- BOTLAR AKTİF");
//                 }


//                 await Task.Delay(60000, stoppingToken);
//             }
//         }

//         // public async Task ChangeBotMode(FirstDbContext _context, List<Bot> bots)
//         // {

//         //     Random rnd = new Random();


//         //     var modes = _context.Modes.ToList();

//         //     foreach (var bot in bots)
//         //     {

//         //         var mode = modes.OrderBy(r => Guid.NewGuid()).FirstOrDefault().Name;


//         //         bot.User.Bio = mode;

//         //         _context.Users.Update(bot.User);

//         //         await _context.SaveChangesAsync();

//         //         var acUser = _context.ActiveUsers.Where(x => x.UserId == bot.User.Id).Include(m => m.User).ThenInclude(p => p.Rank).FirstOrDefault();

//         //         await this._hub.Clients.All.SendAsync("ReturnChangeMode", "ReturnChangeMode", bot.UserId, acUser, mode);


//         //         bot.LastChangeModeTime = DateTime.Now.AddMinutes((int)bot.ChangeModeInterval);

//         //         _context.Bots.Update(bot);

//         //         await _context.SaveChangesAsync();
//         //     }


//         // }
//         // public async Task ChangeBotRoom(SecondDbContext _context, List<Bot> bots)
//         // {

//         //     Random rnd = new Random();


//         //     // var rooms = _context.Rooms.Where(x => x.ChatOpen == true && x.Password == null && x.CanGuestsLogin == true).ToList();

//         //     foreach (var bot in bots)
//         //     {

//         //         // var roomId = rooms.OrderBy(r => Guid.NewGuid()).FirstOrDefault().Id;
//         //         // var roomId = _context.BotRooms.Where(x => x.BotId == bot.Id).OrderBy(r => Guid.NewGuid()).FirstOrDefault().RoomId;

//         //         var active = _context.ActiveUsers.Where(x => x.UserId == bot.UserId).FirstOrDefault();

//         //         if (active != null && active.Id != null)
//         //         {
//         //             active.RoomId = bot.RoomId;

//         //             _context.ActiveUsers.Update(active);

//         //             var room = _context.Rooms.Where(x => x.Id == bot.RoomId).FirstOrDefault();

//         //             room.ActiveCount = _context.ActiveUsers.Where(x => x.RoomId == room.Id).Count();

//         //             _context.Rooms.Update(room);

//         //             await _context.SaveChangesAsync();

//         //             room.ActiveCount = _context.ActiveUsers.Where(x => x.RoomId == bot.RoomId).Count();


//         //             await this._hub.Clients.All.SendAsync("ReturnJoinRoom", "ReturnJoinRoom", bot.RoomId, bot.UserId, room, bot.User);

//         //         }
//         //         else
//         //         {
//         //             var setting = _context.Settings.FirstOrDefault();

//         //             var mode = _context.Modes.Where(x => x.Id == bot.ModeId).FirstOrDefault();

//         //             bot.User.Bio = mode.Name;

//         //             bot.User.IsOnline = true;

//         //             ActiveUser acUs = new ActiveUser();

//         //             acUs.JoinedVoiceChat = false;
//         //             acUs.UserId = (int)bot.UserId;
//         //             acUs.RoomId = setting.RoomId;
//         //             // acUs.ConnectionId = Context.ConnectionId;

//         //             _context.ActiveUsers.Add(acUs);

//         //             _context.Users.Update(bot.User);

//         //             await _context.SaveChangesAsync();

//         //             await this._hub.Clients.All.SendAsync("ReturnOnline", "ReturnOnline", bot.UserId, acUs);
//         //         }

//         //         bot.LastChangeRoomTime = DateTime.Now.AddMinutes((int)bot.ChangeRoomInterval);
//         //         bot.RoomId = bot.RoomId;
//         //         _context.Bots.Update(bot);

//         //         await _context.SaveChangesAsync();

//         //     }

//         // }
//         // public async Task LoginOutBot(ThirdDbContext _context, List<Bot> bots)
//         // {

//         //     foreach (var bot in bots)
//         //     {
//         //         if (bot.LoggedOut == true)
//         //         {
//         //             // ! Giriş Yap
//         //             // var setting = _context.Settings.FirstOrDefault();

//         //             // var us = _context.Users.Where(x => x.Id == bot.UserId).Include(m => m.Rank).FirstOrDefault();

//         //             var olds = _context.ActiveUsers.Where(x => x.Id == bot.UserId).ToList();

//         //             foreach (var old in olds)
//         //             {
//         //                 _context.ActiveUsers.Remove(old);
//         //             }

//         //             await _context.SaveChangesAsync();

//         //             var mode = _context.Modes.Where(x => x.Id == bot.ModeId).FirstOrDefault();

//         //             // if (bot.User.CanInvisible == true)
//         //             // {
//         //             //     bot.User.Bio = "Görünmez";
//         //             // }
//         //             // else
//         //             // {
//         //             bot.User.Bio = mode.Name;
//         //             // }

//         //             bot.User.IsOnline = true;
//         //             bot.RoomId = bot.RoomId;

//         //             ActiveUser acUs = new ActiveUser();

//         //             acUs.JoinedVoiceChat = false;
//         //             acUs.UserId = (int)bot.UserId;
//         //             acUs.RoomId = bot.RoomId;

//         //             _context.ActiveUsers.Add(acUs);

//         //             _context.Bots.Update(bot);
//         //             _context.Users.Update(bot.User);

//         //             await _context.SaveChangesAsync();

//         //             await this._hub.Clients.All.SendAsync("ReturnOnline", "ReturnOnline", bot.UserId, acUs);

//         //             bot.LoggedOut = false;
//         //         }
//         //         else
//         //         {
//         //             // ! Çıkış Yap

//         //             // var mode = _context.Modes.Where(x => x.Name == "Çevrimiçi").FirstOrDefault();

//         //             // var us = _context.Users.Where(x => x.Id == bot.UserId).FirstOrDefault();



//         //             var acUsers = _context.ActiveUsers.Where(x => x.UserId == bot.UserId).ToList();

//         //             foreach (var item in acUsers)
//         //             {
//         //                 _context.ActiveUsers.Remove(item);
//         //             }

//         //             if (bot.User.Password != null)
//         //             {


//         //                 bot.User.IsOnline = false;
//         //                 // if (mode != null && mode.Id != null)
//         //                 // {
//         //                 bot.User.Bio = "Çevrimdışı";
//         //                 // }
//         //                 _context.Users.Update(bot.User);
//         //             }
//         //             else
//         //             {
//         //                 // us.Username = Guid.NewGuid().ToString();
//         //                 // us.IsActive = false;

//         //                 // _context.Users.Update(us);

//         //                 Console.WriteLine("KULLANICI SİLİNİYOR");

//         //                 await UserService.DeleteUser(_context, bot.User.Id);

//         //                 Console.WriteLine("KULLANICI SİLİNDİ 2");
//         //             }


//         //             await _context.SaveChangesAsync();

//         //             await this._hub.Clients.All.SendAsync("ReturnOffline", "ReturnOffline", bot.UserId);

//         //             bot.LoggedOut = true;
//         //         }

//         //         bot.LastLoginOutTime = DateTime.Now.AddMinutes((int)bot.LoginOutInterval);

//         //         _context.Bots.Update(bot);

//         //         await _context.SaveChangesAsync();
//         //     }

//         // }

//     }
// }
