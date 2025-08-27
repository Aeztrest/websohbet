using System.Collections.Immutable;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using MediaToolkit;
using MediaToolkit.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using websocketbackend.Models;
using websocketbackend.Models.Dto;
using websocketbackend.Services;
using websocketbackend.Sockets;

namespace websocketbackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemController : ControllerBase
    {


        private readonly AppDbContext _context;
        public ILogger<User> _logger;
        public IWebHostEnvironment _hostingEnvironment;
        private readonly IHttpContextAccessor _http;
        private readonly IConfiguration _configuration;

        private IHubContext<RoomHub> _hub;
        public SystemController(AppDbContext context, ILogger<User> logger, IWebHostEnvironment hostingEnvironment, IHttpContextAccessor http, IConfiguration configuration, IHubContext<RoomHub> hub)
        {
            _context = context;
            _logger = logger;
            _hostingEnvironment = hostingEnvironment;
            _http = http;
            _configuration = configuration;
            _hub = hub;
        }

        [HttpGet("GetNextUserId")]
        public async Task<IActionResult> GetNextUserId()
        {
            try
            {


                var us = _context.Users.OrderByDescending(x => x.Id).Include(m => m.Rank).FirstOrDefault();

                if (us != null && us.Id != null)
                {
                    return Ok(us.Id + 1);

                }
                else
                {
                    return Ok(1);
                }


            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("RegisterWithUsername")]
        public async Task<IActionResult> RegisterWithUsername([FromBody] User dto)
        {
            try
            {



                var old = _context.Users.Where(x => x.Username == dto.Username).Include(m => m.Rank).FirstOrDefault();

                if (old != null && old.Id != null)
                {
                    return BadRequest("var");
                }

                var setting = _context.Settings.FirstOrDefault();

                if (setting.JustUsers == true)
                {
                    return BadRequest("justuser");
                }

                dto.Bio = "Çevrimiçi";

                _context.Users.Add(dto);

                await _context.SaveChangesAsync();

                return Ok(dto);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            try
            {

                var old = _context.Users.Where(x => x.Id == dto.Id).Include(m => m.Rank).FirstOrDefault();

                old.Password = dto.Password;

                _context.Users.Update(old);

                await _context.SaveChangesAsync();

                return Ok(old);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("ChangeUsername")]
        public async Task<IActionResult> ChangeUsername([FromBody] ChangeUsernameDto dto)
        {
            try
            {

                var old = _context.Users.Where(x => x.Username == dto.Username && x.Id != dto.Id).Include(m => m.Rank).FirstOrDefault();

                if (old != null && old.Id != null)
                {
                    return BadRequest("var");
                }
                else
                {
                    var us = _context.Users.Where(x => x.Id == dto.Id).Include(m => m.Rank).FirstOrDefault();
                    us.Username = dto.Username;

                    _context.Users.Update(us);

                    await _context.SaveChangesAsync();

                    return Ok(us);
                }

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("UpdateUserWithoutInfo")]
        public async Task<IActionResult> UpdateUserWithoutInfo([FromBody] User dto)
        {
            try
            {

                var sonuc = await UserService.FindChangeOnUpdateUser(_context, _hub, dto.Id, dto);


                var old = _context.Users.Where(x => x.Username == dto.Username && x.Id != dto.Id).FirstOrDefault();

                if (old != null && old.Id != null)
                {
                    return BadRequest("var");
                }



                _context.Users.Update(dto);

                await _context.SaveChangesAsync();

                return Ok(dto);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("UpdateUser")]
        public async Task<IActionResult> UpdateUser([FromBody] User dto)
        {
            try
            {

                var sonuc = await UserService.FindChangeOnUpdateUser(_context, _hub, dto.Id, dto);


                var old = _context.Users.Where(x => x.Username == dto.Username && x.Id != dto.Id).FirstOrDefault();

                if (old != null && old.Id != null)
                {
                    return BadRequest("var");
                }



                _context.Users.Update(dto);

                await _context.SaveChangesAsync();

                await _hub.Clients.All.SendAsync("ReturnUpdateUser", "ReturnUpdateUser", dto);

                return Ok(dto);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }



        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var us = _context.Users.Where(x => x.Username == dto.Username && x.Password == dto.Password && x.IsActive == true && x.Banned == false).Include(m => m.Rank).FirstOrDefault();

                if (us != null && us.Id != null)
                {

                    var active = _context.ActiveUsers.Where(x => x.UserId == us.Id).ToList();

                    if (active != null && active.Count >= 1)
                    {
                        return BadRequest("aktif");
                    }
                }

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("DeleteUser")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var us = _context.Users.Where(x => x.Id == id).FirstOrDefault();

                // us.IsActive = false;

                // _context.Users.Update(us);

                // await _context.SaveChangesAsync();

                await UserService.DeleteUser(_context, id);

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var us = _context.Users.Where(x => x.IsActive == true).Include(m => m.Rank).ToList();


                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetAllUsersWithTake")]
        public async Task<IActionResult> GetAllUsersWithTake(int skip, int take, String? key)
        {
            try
            {

                List<User> us = new List<User>();

                if (key != null)
                {
                    us = _context.Users.Where(x => x.IsActive == true && x.Password != null && x.RankId == null && x.Username.ToLower().Contains(key.ToLower())).OrderByDescending(p => p.Id).Skip(skip * take).Take(take).ToList();
                }
                else
                {
                    us = _context.Users.Where(x => x.IsActive == true && x.Password != null && x.RankId == null).OrderByDescending(p => p.Id).Skip(skip * take).Take(take).ToList();

                }


                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetUser")]
        public async Task<IActionResult> GetUser(int id)
        {
            try
            {
                var us = _context.Users.Where(x => x.Id == id).Include(m => m.Rank).FirstOrDefault();


                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("BanUser")]
        public async Task<IActionResult> BanUser(int id)
        {
            try
            {
                var us = _context.Users.Where(x => x.Id == id).Include(m => m.Rank).FirstOrDefault();

                us.IsActive = false;
                us.Banned = true;

                _context.Users.Update(us);

                var lastIp = _context.LoginLogs.Where(x => x.UserId == id).OrderByDescending(p => p.CreateTime).FirstOrDefault().IpAddress;

                BannedAddress ad = new BannedAddress();
                ad.IpAddress = lastIp;

                _context.BannedAddresses.Add(ad);

                await _context.SaveChangesAsync();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("RemoveUserBan")]
        public async Task<IActionResult> RemoveUserBan(int id)
        {
            try
            {
                var us = _context.Users.Where(x => x.Id == id).Include(m => m.Rank).FirstOrDefault();

                us.IsActive = true;
                us.Banned = false;
                us.BannerId = null;
                us.BannerUsername = null;

                _context.Users.Update(us);

                var lastIp = _context.LoginLogs.Where(x => x.UserId == id).OrderByDescending(p => p.CreateTime).FirstOrDefault().IpAddress;

                var adres = _context.BannedAddresses.Where(x => x.IpAddress == lastIp).FirstOrDefault();

                _context.BannedAddresses.Remove(adres);

                await _context.SaveChangesAsync();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetBannedUsers")]
        public async Task<IActionResult> GetBannedUsers(int skip, int take)
        {
            try
            {
                return Ok(_context.Users.Where(x => x.Banned == true).Include(m => m.Rank).OrderByDescending(p => p.Id).Skip(skip * take).Take(take).ToList());

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetBannedAddresses")]
        public async Task<IActionResult> GetBannedAddresses()
        {
            try
            {
                return Ok(_context.BannedAddresses.ToList());

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpPost("CreateAnnouncement")]
        public async Task<IActionResult> CreateAnnouncement([FromBody] Announcement ann)
        {
            try
            {
                _context.Announcements.Add(ann);

                await _context.SaveChangesAsync();

                return Ok(ann);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("UpdateAnnouncement")]
        public async Task<IActionResult> UpdateAnnouncement([FromBody] Announcement ann)
        {
            try
            {
                _context.Announcements.Update(ann);

                await _context.SaveChangesAsync();

                return Ok(ann);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetAllAnnouncements")]
        public async Task<IActionResult> GetAllAnnouncements()
        {
            try
            {

                return Ok(_context.Announcements.Where(x => x.FinishDate > DateTime.Now && x.IsActive == true).ToList());

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetAnnouncement")]
        public async Task<IActionResult> GetAnnouncement(int id)
        {
            try
            {

                var ann = _context.Announcements.Where(x => x.Id == id).FirstOrDefault();

                return Ok(ann);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("DeleteAnnouncement")]
        public async Task<IActionResult> DeleteAnnouncement(int id)
        {
            try
            {

                var ann = _context.Announcements.Where(x => x.Id == id).FirstOrDefault();

                ann.IsActive = false;

                ann.FinishDate = DateTime.Now;

                _context.Announcements.Update(ann);

                await _context.SaveChangesAsync();

                return Ok(ann);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("CreateAdminLog")]
        public async Task<IActionResult> CreateAdminLog(AdminLog dto)
        {
            try
            {

                _context.AdminLogs.Add(dto);

                await _context.SaveChangesAsync();

                return Ok(dto);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetAllAdminLogs")]
        public async Task<IActionResult> GetAllAdminLogs(int skip, int take, string? key)
        {
            try
            {
                List<AdminLog> log = new List<AdminLog>();

                if (key != null)
                {

                    log = _context.AdminLogs.Include(x => x.User).ThenInclude(p => p.Rank).Where(x => x.Process.ToLower().Contains(key.ToLower()) || x.User.Username.ToLower().Contains(key.ToLower())).OrderByDescending(x => x.Id).Skip(skip * take).Take(take).ToList();
                }
                else
                {
                    log = _context.AdminLogs.Include(x => x.User).ThenInclude(p => p.Rank).OrderByDescending(x => x.Id).Skip(skip * take).Take(take).ToList();
                }


                return Ok(log);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetAdminLogs")]
        public async Task<IActionResult> GetAdminLogs(int id)
        {
            try
            {

                return Ok(_context.AdminLogs.Where(x => x.UserId == id).OrderByDescending(p => p.CreateTime).ToList());

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetAllAdmins")]
        public async Task<IActionResult> GetAllAdmins()
        {
            try
            {

                return Ok(_context.Users.Where(x => x.IsActive == true && x.RankId != null).Include(m => m.Rank).OrderByDescending(p => p.CreateTime).ToList());

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("ResetUserRank")]
        public async Task<IActionResult> GetAllAdmins(int id)
        {
            try
            {
                var us = _context.Users.Where(x => x.Id == id).FirstOrDefault();

                us.RankId = null;
                us.CanChangeUserRank = false;
                us.CanChangeUserLevel = false;
                us.CanUpdateUser = false;
                us.CanDeleteUser = false;
                us.CanUpdateRank = false;
                us.CanDeleteRank = false;
                us.CanCreateRank = false;
                us.CanSeeRoomPassword = false;
                us.CanUpdateRoom = false;
                us.CanDeleteRoom = false;
                us.CanCreateRoom = false;
                us.CanUpdateRadio = false;
                us.CanSeeBotPanel = false;
                us.CanClearChat = false;
                us.CanMoveUser = false;
                us.CanSendGlobalMessage = false;
                us.CanInvisible = false;
                us.CanKickFromRoom = false;
                us.CanKickFromSystem = false;
                us.CanBanUser = false;
                us.CanSeeLoginLogs = false;
                us.CanSeeAdminPanel = false;
                us.CanUpdateSetting = false;
                us.CanEditBadWords = false;
                us.CanResetSystem = false;
                us.CanSeeAdminLogs = false;

                _context.Users.Update(us);

                await _context.SaveChangesAsync();

                await _hub.Clients.All.SendAsync("ReturnUpdateUser", "ReturnUpdateUser", us);

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpPost("CreateBadWord")]
        public async Task<IActionResult> CreateBadWord([FromBody] BadWord dto)
        {
            try
            {

                _context.BadWords.Add(dto);

                await _context.SaveChangesAsync();

                return Ok(dto);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpPost("UpdateBadWord")]
        public async Task<IActionResult> UpdateBadWord([FromBody] BadWord dto)
        {
            try
            {

                _context.BadWords.Update(dto);

                await _context.SaveChangesAsync();

                return Ok(dto);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetAllBadWords")]
        public async Task<IActionResult> GetAllBadWords()
        {
            try
            {



                return Ok(_context.BadWords.OrderByDescending(p => p.CreateTime).ToList());

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpGet("GetBadWord")]
        public async Task<IActionResult> GetBadWord(int id)
        {
            try
            {



                return Ok(_context.BadWords.Where(x => x.Id == id).FirstOrDefault());

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("DeleteBadWord")]
        public async Task<IActionResult> DeleteBadWord(int id)
        {
            try
            {
                var dto = _context.BadWords.Where(x => x.Id == id).FirstOrDefault();

                _context.BadWords.Remove(dto);

                await _context.SaveChangesAsync();

                return Ok(dto);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("ClearBannedIps")]
        public async Task<IActionResult> ClearBannedIps()
        {
            try
            {
                var dto = _context.BannedAddresses.ToList();

                foreach (var item in dto)
                {
                    _context.BannedAddresses.Remove(item);
                }

                await _context.SaveChangesAsync();

                return Ok(dto);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("BlockUser")]
        public async Task<IActionResult> BlockUser(int userId, int secondUserId)
        {
            try
            {
                BlockedUser us = new BlockedUser();

                us.UserId = userId;
                us.SecondUserId = secondUserId;

                _context.BlockedUsers.Add(us);

                await _context.SaveChangesAsync();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("UnblockUser")]
        public async Task<IActionResult> UnblockUser(int userId, int secondUserId)
        {
            try
            {
                var us = _context.BlockedUsers.Where(x => (x.UserId == userId && x.SecondUserId == secondUserId) || (x.UserId == secondUserId && x.SecondUserId == userId)).FirstOrDefault();

                _context.BlockedUsers.Remove(us);

                await _context.SaveChangesAsync();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetUsersBlockedList")]
        public async Task<IActionResult> GetUsersBlockedList(int id)
        {
            try
            {
                var us = _context.BlockedUsers.Where(x => x.UserId == id).ToList();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpGet("CheckUserBlocked")]
        public async Task<IActionResult> CheckUserBlocked(int userId, int secondUserId)
        {
            try
            {
                var us = _context.BlockedUsers.Where(x => (x.UserId == userId && x.SecondUserId == secondUserId) || (x.UserId == secondUserId && x.SecondUserId == userId)).FirstOrDefault();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("AddFavoriteRoom")]
        public async Task<IActionResult> AddFavoriteRoom(int userId, int roomId)
        {
            try
            {
                FavoriteRoom us = new FavoriteRoom();

                us.UserId = userId;
                us.RoomId = roomId;

                _context.FavoriteRooms.Add(us);

                await _context.SaveChangesAsync();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("RemoveFavoriteRoom")]
        public async Task<IActionResult> RemoveFavoriteRoom(int userId, int roomId)
        {
            try
            {
                var us = _context.FavoriteRooms.Where(x => x.UserId == userId && x.RoomId == roomId).FirstOrDefault();

                _context.FavoriteRooms.Remove(us);

                await _context.SaveChangesAsync();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetUserFavoriteRooms")]
        public async Task<IActionResult> GetUserFavoriteRooms(int id)
        {
            try
            {
                var us = _context.FavoriteRooms.Where(x => x.UserId == id).ToList();


                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("CheckUserFavoriteRoom")]
        public async Task<IActionResult> CheckUserFavoriteRoom(int userId, int roomId)
        {
            try
            {
                var us = _context.FavoriteRooms.Where(x => x.UserId == userId && x.RoomId == roomId).FirstOrDefault();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }




        [HttpGet("AddFavoriteUser")]
        public async Task<IActionResult> AddFavoriteUser(int userId, int secondUserId)
        {
            try
            {
                FavoriteUser us = new FavoriteUser();

                us.UserId = userId;
                us.SecondUserId = secondUserId;

                _context.FavoriteUsers.Add(us);

                await _context.SaveChangesAsync();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("RemoveFavoriteUser")]
        public async Task<IActionResult> RemoveFavoriteUser(int userId, int secondUserId)
        {
            try
            {
                var us = _context.FavoriteUsers.Where(x => x.UserId == userId && x.SecondUserId == secondUserId).FirstOrDefault();

                _context.FavoriteUsers.Remove(us);

                await _context.SaveChangesAsync();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetUserFavoriteUsers")]
        public async Task<IActionResult> GetUserFavoriteUsers(int id)
        {
            try
            {
                var us = _context.FavoriteUsers.Where(x => x.UserId == id).Include(t => t.User).ThenInclude(y => y.Rank).Select(m => new
                {
                    CreateTime = m.CreateTime,
                    Id = m.Id,
                    IsActive = m.IsActive,
                    SecondUser = _context.Users.Where(t => t.Id == m.SecondUserId).Include(r => r.Rank).FirstOrDefault(),
                    SecondUserId = m.SecondUserId,
                    User = m.User,
                    UserId = m.UserId
                }).ToList();


                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("CheckUserFavoriteUser")]
        public async Task<IActionResult> CheckUserFavoriteUser(int userId, int secondUserId)
        {
            try
            {
                var us = _context.FavoriteUsers.Where(x => x.UserId == userId && x.SecondUserId == secondUserId).FirstOrDefault();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpGet("AddInvisibleUser")]
        public async Task<IActionResult> AddInvisibleUser(int userId, int secondUserId)
        {
            try
            {
                var us = _context.InvisibleUsers.Where(x => x.UserId == userId && x.SecondUserId == secondUserId).FirstOrDefault();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("RemoveInvisibleUser")]
        public async Task<IActionResult> RemoveInvisibleUser(int userId, int secondUserId)
        {
            try
            {
                var us = _context.InvisibleUsers.Where(x => x.UserId == userId && x.SecondUserId == secondUserId).FirstOrDefault();

                _context.InvisibleUsers.Remove(us);

                await _context.SaveChangesAsync();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetUserInvisibleUsers")]
        public async Task<IActionResult> GetUserInvisibleUsers(int id)
        {
            try
            {
                var us = _context.InvisibleUsers.Where(x => x.UserId == id).ToList();


                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("CheckUserInvisibleUser")]
        public async Task<IActionResult> CheckUserInvisibleUser(int userId, int secondUserId)
        {
            try
            {
                var us = _context.InvisibleUsers.Where(x => x.UserId == userId && x.SecondUserId == secondUserId).FirstOrDefault();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetUserPrivateChats")]
        public async Task<IActionResult> GetUserPrivateChats(int userId)
        {
            try
            {
                var us = _context.PrivateChats.Where(x => x.UserId == userId || x.SecondUserId == userId).Include(m => m.User).ThenInclude(p => p.Rank).OrderByDescending(p => p.LastMessageDate).Select(m => new
                {
                    CreateTime = m.CreateTime,
                    Id = m.Id,
                    IsActive = m.IsActive,
                    LastMessage = m.LastMessage,
                    LastMessageDate = m.LastMessageDate,
                    LastMessageFile = m.LastMessageFile,
                    LastMessageSeen = m.LastMessageSeen,
                    LastMessageUserId = m.LastMessageUserId,
                    UserId = m.UserId,
                    User = m.User,
                    SecondUserId = m.SecondUserId,
                    SecondUser = _context.Users.Where(x => x.Id == m.SecondUserId).Include(t => t.Rank).FirstOrDefault()

                }).ToList();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetChatWithUsers")]
        public async Task<IActionResult> GetChatWithUsers(int userId, int secondUserId)
        {
            try
            {
                var chat = _context.PrivateChats.Where(x => (x.UserId == userId && x.SecondUserId == secondUserId) || (x.UserId == secondUserId & x.SecondUserId == userId)).Include(m => m.User).ThenInclude(p => p.Rank).Select(p => new
                {
                    CreateTime = p.CreateTime,
                    Id = p.Id,
                    IsActive = p.IsActive,
                    LastMessage = p.LastMessage,
                    LastMessageDate = p.LastMessageDate,
                    LastMessageFile = p.LastMessageFile,
                    LastMessageSeen = p.LastMessageSeen,
                    LastMessageUserId = p.LastMessageUserId,
                    SecondUser = _context.Users.Where(x => x.Id == p.SecondUserId).Include(t => t.Rank).FirstOrDefault(),
                    SecondUserId = p.SecondUserId,
                    User = p.User,
                    UserId = p.UserId

                }).FirstOrDefault();

                // if (chat != null && chat.Id != null)
                // {

                return Ok(chat);

                // }
                // else
                // {
                //     PrivateChat newChat = new PrivateChat();

                //     newChat.CreateTime = DateTime.Now;
                //     newChat.IsActive = true;
                //     newChat.LastMessage = "";
                //     newChat.LastMessageDate = DateTime.Now;
                //     newChat.LastMessageFile = false;
                //     newChat.SecondUserId = secondUserId;
                //     newChat.UserId = userId;
                //     newChat.IsActive = false;

                //     _context.PrivateChats.Add(newChat);

                //     await _context.SaveChangesAsync();



                //     return Ok(_context.PrivateChats.Where(x => x.Id == newChat.Id).Include(m => m.User).ThenInclude(p => p.Rank).Select(p => new
                //     {
                //         CreateTime = p.CreateTime,
                //         Id = p.Id,
                //         IsActive = p.IsActive,
                //         LastMessage = p.LastMessage,
                //         LastMessageDate = p.LastMessageDate,
                //         LastMessageFile = p.LastMessageFile,
                //         LastMessageSeen = p.LastMessageSeen,
                //         LastMessageUserId = p.LastMessageUserId,
                //         SecondUser = _context.Users.Where(x => x.Id == p.SecondUserId).Include(y => y.Rank).FirstOrDefault(),
                //         SecondUserId = p.SecondUserId,
                //         User = p.User,
                //         UserId = p.UserId

                //     }).FirstOrDefault());
                // }


            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("DeletePrivateChatMessages")]
        public async Task<IActionResult> DeletePrivateChatMessages(int id)
        {
            try
            {


                var messages = _context.PrivateMessages.Where(x => x.PrivateChatId == id).ToList();

                foreach (var message in messages)
                {
                    _context.PrivateMessages.Remove(message);


                }

                await _context.SaveChangesAsync();


                return Ok(messages);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("DeletePrivateChat")]
        public async Task<IActionResult> DeletePrivateChat(int id)
        {
            try
            {


                var messages = _context.PrivateMessages.Where(x => x.PrivateChatId == id).ToList();

                foreach (var message in messages)
                {
                    _context.PrivateMessages.Remove(message);


                }

                var chat = _context.PrivateChats.Where(x => x.Id == id).FirstOrDefault();

                _context.PrivateChats.Remove(chat);

                await _context.SaveChangesAsync();


                return Ok(chat);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("CreatePrivateChat")]
        public async Task<IActionResult> CreatePrivateChat([FromBody] PrivateChat chat)
        {
            try
            {

                _context.PrivateChats.Add(chat);

                await _context.SaveChangesAsync();

                return Ok(chat);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("SendPrivateMessage")]
        public async Task<IActionResult> SendPrivateMessage([FromBody] PrivateMessage mes)
        {
            try
            {

                var chat = _context.PrivateChats.Where(x => x.Id == mes.PrivateChatId).FirstOrDefault();

                chat.LastMessage = mes.Message;
                chat.LastMessageDate = DateTime.Now;
                chat.LastMessageSeen = false;
                chat.LastMessageUserId = (int)mes.UserId;

                _context.PrivateChats.Update(chat);

                _context.PrivateMessages.Add(mes);

                await _context.SaveChangesAsync();

                return Ok(mes);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetChatMessages")]
        public async Task<IActionResult> GetChatMessages(int chatId)
        {
            try
            {


                return Ok(_context.PrivateMessages.Where(x => x.PrivateChatId == chatId).OrderByDescending(p => p.CreateTime).ToList());

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("CreateRadio")]
        public async Task<IActionResult> CreateRadio([FromBody] Radio radio)
        {
            try
            {

                _context.Radios.Add(radio);

                await _context.SaveChangesAsync();

                return Ok(radio);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("UpdateRadio")]
        public async Task<IActionResult> UpdateRadio([FromBody] Radio radio)
        {
            try
            {

                _context.Radios.Update(radio);

                await _context.SaveChangesAsync();

                return Ok(radio);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetAllRadios")]
        public async Task<IActionResult> GetAllRadios()
        {
            try
            {


                return Ok(_context.Radios.OrderByDescending(p => p.CreateTime).ToList());

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }



        [HttpGet("GetRadio")]
        public async Task<IActionResult> GetRadio(int id)
        {
            try
            {

                var radio = _context.Radios.Where(x => x.Id == id).FirstOrDefault();

                return Ok(radio);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("DeleteRadio")]
        public async Task<IActionResult> DeleteRadio(int id)
        {
            try
            {

                var radio = _context.Radios.Where(x => x.Id == id).FirstOrDefault();

                _context.Radios.Remove(radio);

                await _context.SaveChangesAsync();

                return Ok(radio);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("CreateRank")]
        public async Task<IActionResult> CreateRank([FromBody] Rank rank)
        {
            try
            {

                int lastRank = 0;

                if (_context.Ranks.Count() >= 1)
                {


                    lastRank = _context.Ranks.Where(x => x.IsActive == true && x.Level != 30).OrderByDescending(y => y.Level).FirstOrDefault().Level;

                    var ranks = _context.Ranks.ToList();

                    if (lastRank >= 26)
                    {
                        return BadRequest("var");
                    }
                }
                else
                {
                    // TODO: - root rankı oluştur
                    Rank rootRank = new Rank();

                    // rootRank.Id = 30;
                    rootRank.CanBanUser = true;
                    rootRank.CanChangeUserLevel = true;
                    rootRank.CanChangeUserRank = true;
                    rootRank.CanClearChat = true;
                    rootRank.CanCreateRank = true;
                    rootRank.CanCreateRoom = true;
                    rootRank.CanDeleteRank = true;
                    rootRank.CanDeleteRoom = true;
                    rootRank.CanDeleteUser = true;
                    rootRank.CanEditBadWords = true;
                    rootRank.CanInvisible = true;
                    rootRank.CanKickFromRoom = true;
                    rootRank.CanKickFromSystem = true;
                    rootRank.CanMoveUser = true;
                    rootRank.CanResetSystem = true;
                    rootRank.CanSeeAdminLogs = true;
                    rootRank.CanSeeAdminPanel = true;
                    rootRank.CanSeeBotPanel = true;
                    rootRank.CanSeeLoginLogs = true;
                    rootRank.CanSeeRoomPassword = true;
                    rootRank.CanSendGlobalMessage = true;
                    rootRank.CanUpdateRadio = true;
                    rootRank.CanUpdateRank = true;
                    rootRank.CanUpdateRoom = true;
                    rootRank.CanUpdateSetting = true;
                    rootRank.CanUpdateUser = true;
                    rootRank.Color = "ff443a49";
                    rootRank.Level = 30;
                    rootRank.Name = "ROOT";
                    rootRank.IsActive = true;

                    _context.Ranks.Add(rootRank);

                    await _context.SaveChangesAsync();
                }




                _context.Ranks.Add(rank);

                await _context.SaveChangesAsync();

                rank.Level = lastRank + 1;

                _context.Ranks.Update(rank);

                await _context.SaveChangesAsync();

                return Ok(rank);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpPost("UpdateRank")]
        public async Task<IActionResult> UpdateRank([FromBody] Rank rank)
        {
            try
            {

                _context.Ranks.Update(rank);

                await _context.SaveChangesAsync();

                return Ok(rank);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }



        [HttpGet("GetAllRanks")]
        public async Task<IActionResult> GetAllRanks()
        {
            try
            {

                var rank = _context.Ranks.Where(x => x.IsActive == true).OrderBy(p => p.Level).ToList();

                return Ok(rank);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }



        [HttpGet("GetRank")]
        public async Task<IActionResult> GetRank(int id)
        {
            try
            {

                var rank = _context.Ranks.Where(x => x.Id == id).FirstOrDefault();

                return Ok(rank);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpGet("DeleteRank")]
        public async Task<IActionResult> DeleteRank(int id)
        {
            try
            {

                var rank = _context.Ranks.Where(x => x.Id == id).FirstOrDefault();

                rank.IsActive = false;

                _context.Ranks.Update(rank);

                await _context.SaveChangesAsync();

                return Ok(rank);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpPost("AddRankedUser")]
        public async Task<IActionResult> AddRankedUser([FromBody] RankedUser us)
        {
            try
            {

                _context.RankedUsers.Add(us);

                await _context.SaveChangesAsync();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }



        [HttpPost("UpdateRankedUser")]
        public async Task<IActionResult> UpdateRankedUser([FromBody] RankedUser us)
        {
            try
            {

                _context.RankedUsers.Update(us);

                await _context.SaveChangesAsync();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }



        [HttpGet("GetAllRankedUsers")]
        public async Task<IActionResult> GetAllRankedUsers()
        {
            try
            {

                var us = _context.RankedUsers.OrderByDescending(p => p.CreateTime).ToList();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpGet("GetRoomRankedUsers")]
        public async Task<IActionResult> GetRoomRankedUsers(int roomId)
        {
            try
            {

                var us = _context.RankedUsers.Where(x => x.RoomId == roomId).OrderByDescending(p => p.CreateTime).ToList();

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("DeleteRankedUser")]
        public async Task<IActionResult> DeleteRankedUser(int rankedUserId)
        {
            try
            {

                var us = _context.RankedUsers.Where(x => x.Id == rankedUserId).FirstOrDefault();

                _context.RankedUsers.Remove(us);

                return Ok(us);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("ReportMessage")]
        public async Task<IActionResult> ReportMessage([FromBody] ReportMessage mes)
        {
            try
            {

                _context.ReportMessages.Add(mes);

                await _context.SaveChangesAsync();

                return Ok(mes);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetAllReportMessages")]
        public async Task<IActionResult> GetAllReportMessages()
        {
            try
            {

                var mes = _context.ReportMessages.OrderByDescending(p => p.CreateTime).ToList();

                return Ok(mes);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetOpenReportMessages")]
        public async Task<IActionResult> GetOpenReportMessages()
        {
            try
            {

                var mes = _context.ReportMessages.Where(x => x.IsClosed == false).OrderByDescending(p => p.CreateTime).ToList();

                return Ok(mes);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetClosedReportMessages")]
        public async Task<IActionResult> GetClosedReportMessages()
        {
            try
            {

                var mes = _context.ReportMessages.Where(x => x.IsClosed == true).OrderByDescending(p => p.CreateTime).ToList();

                return Ok(mes);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetReportMessage")]
        public async Task<IActionResult> GetReportMessage(int id)
        {
            try
            {

                var mes = _context.ReportMessages.Where(x => x.Id == id).FirstOrDefault();

                return Ok(mes);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpGet("DeleteReportMessage")]
        public async Task<IActionResult> DeleteReportMessage(int id)
        {
            try
            {

                var mes = _context.ReportMessages.Where(x => x.Id == id).FirstOrDefault();

                _context.ReportMessages.Remove(mes);

                return Ok(mes);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("ReportUser")]
        public async Task<IActionResult> ReportUser([FromBody] ReportUser mes)
        {
            try
            {

                _context.ReportUsers.Add(mes);

                await _context.SaveChangesAsync();

                return Ok(mes);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetAllReportUsers")]
        public async Task<IActionResult> GetAllReportUsers()
        {
            try
            {

                var mes = _context.ReportUsers.OrderByDescending(p => p.CreateTime).ToList();

                return Ok(mes);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetOpenReportUsers")]
        public async Task<IActionResult> GetOpenReportUsers()
        {
            try
            {

                var mes = _context.ReportUsers.Where(x => x.IsClosed == false).OrderByDescending(p => p.CreateTime).ToList();

                return Ok(mes);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetClosedReportUsers")]
        public async Task<IActionResult> GetClosedReportUsers()
        {
            try
            {

                var mes = _context.ReportUsers.Where(x => x.IsClosed == true).OrderByDescending(p => p.CreateTime).ToList();

                return Ok(mes);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetReportUser")]
        public async Task<IActionResult> GetReportUser(int id)
        {
            try
            {

                var mes = _context.ReportUsers.Where(x => x.Id == id).FirstOrDefault();

                return Ok(mes);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpGet("DeleteReportUser")]
        public async Task<IActionResult> DeleteReportUser(int id)
        {
            try
            {

                var mes = _context.ReportUsers.Where(x => x.Id == id).FirstOrDefault();

                _context.ReportUsers.Remove(mes);

                return Ok(mes);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("CreateRoom")]
        public async Task<IActionResult> CreateRoom([FromBody] Room room)
        {
            try
            {

                _context.Rooms.Add(room);

                await _context.SaveChangesAsync();

                await _hub.Clients.All.SendAsync("ReturnCreateRoom", "ReturnCreateRoom", room);

                return Ok(room);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("UpdateRoom")]
        public async Task<IActionResult> UpdateRoom([FromBody] Room room)
        {
            try
            {

                _context.Rooms.Update(room);

                await _context.SaveChangesAsync();

                room = _context.Rooms.Where(x => x.Id == room.Id).Include(m => m.User).ThenInclude(p => p.Rank).FirstOrDefault();

                await _hub.Clients.All.SendAsync("ReturnUpdateRoom", "ReturnUpdateRoom", room);

                return Ok(room);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetAllRooms")]
        public async Task<IActionResult> GetAllRooms()
        {
            try
            {
                var room = _context.Rooms.Where(x => x.IsActive == true).Include(p => p.User).ThenInclude(p => p.Rank).OrderBy(p => p.Index).ToList();

                return Ok(room);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpGet("GetRoom")]
        public async Task<IActionResult> GetRoom(int id)
        {
            try
            {
                var room = _context.Rooms.Where(x => x.Id == id).Include(p => p.User).ThenInclude(p => p.Rank).FirstOrDefault();

                return Ok(room);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("DeleteRoom")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            try
            {
                var room = _context.Rooms.Where(x => x.Id == id).Include(p => p.User).ThenInclude(p => p.Rank).FirstOrDefault();

                room.IsActive = false;

                _context.Rooms.Update(room);

                await _context.SaveChangesAsync();

                await _hub.Clients.All.SendAsync("ReturnDeleteRoom", "ReturnDeleteRoom", room);

                return Ok(room);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetAllActiveUsers")]
        public async Task<IActionResult> GetAllActiveUsers()
        {
            try
            {
                var room = _context.ActiveUsers.Include(m => m.User).ThenInclude(p => p.Rank).OrderByDescending(p => p.CreateTime).ToList();

                return Ok(room);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetRoomActiveUsers")]
        public async Task<IActionResult> GetRoomActiveUsers(int roomId)
        {
            try
            {
                var room = _context.ActiveUsers.Where(x => x.RoomId == roomId).Include(m => m.User).ThenInclude(p => p.Rank).OrderByDescending(p => p.CreateTime).ToList();

                return Ok(room);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("SendRoomMessage")]
        public async Task<IActionResult> SendRoomMessage([FromBody] RoomMessage mes)
        {
            try
            {
                _context.RoomMessages.Add(mes);

                await _context.SaveChangesAsync();

                return Ok(mes);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("SendUserComment")]
        public async Task<IActionResult> SendUserComment([FromBody] UserComment com)
        {
            try
            {
                _context.UserComments.Add(com);

                await _context.SaveChangesAsync();

                return Ok(com);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpGet("GetUserComments")]
        public async Task<IActionResult> GetUserComments(int id)
        {
            try
            {
                var com = _context.UserComments.Where(x => x.SecondUserId == id).Include(m => m.User).ThenInclude(p => p.Rank).Select(p => new
                {
                    Comment = p.Comment,
                    CreateTime = p.CreateTime,
                    Id = p.Id,
                    IsAccepted = p.IsAccepted,
                    IsActive = p.IsActive,
                    SecondUser = _context.Users.Where(t => t.Id == p.SecondUserId).Include(p => p.Rank).FirstOrDefault(),
                    SecondUserId = p.SecondUserId,
                    User = p.User,
                    UserId = p.UserId
                }).ToList();

                return Ok(com);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpGet("AcceptComment")]
        public async Task<IActionResult> AcceptComment(int id)
        {
            try
            {
                var com = _context.UserComments.Where(x => x.Id == id).FirstOrDefault();

                com.IsAccepted = true;

                _context.UserComments.Update(com);

                await _context.SaveChangesAsync();

                return Ok(com);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("DeleteComment")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            try
            {
                var com = _context.UserComments.Where(x => x.Id == id).FirstOrDefault();

                _context.UserComments.Remove(com);

                await _context.SaveChangesAsync();

                return Ok(com);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpGet("GetAllComments")]
        public async Task<IActionResult> GetAllComments()
        {
            try
            {
                var com = _context.UserComments.Include(x => x.User).ThenInclude(p => p.Rank).OrderByDescending(p => p.CreateTime).Select(m => new
                {
                    Comment = m.Comment,
                    CreateTime = m.CreateTime,
                    Id = m.Id,
                    IsAccepted = m.IsAccepted,
                    IsActive = m.IsActive,
                    UserId = m.UserId,
                    User = m.User,
                    SecondUserId = m.SecondUserId,
                    SecondUser = _context.Users.Where(x => x.Id == m.SecondUserId).Include(t => t.Rank).FirstOrDefault()
                }).ToList();

                return Ok(com);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("CreateLoginLog")]
        public async Task<IActionResult> CreateLoginLog([FromBody] LoginLog log)
        {
            try
            {

                var us = _context.Users.Where(x => x.Id == log.UserId).FirstOrDefault();

                us.Os = log.Os;

                _context.Users.Update(us);

                _context.LoginLogs.Add(log);

                await _context.SaveChangesAsync();

                return Ok(log);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpGet("GetAllLoginLogs")]
        public async Task<IActionResult> GetAllLoginLogs(int skip, int take, string? key)
        {
            try
            {
                List<LoginLog> log = new List<LoginLog>();

                if (key != null)
                {

                    log = _context.LoginLogs.Include(x => x.User).ThenInclude(p => p.Rank).Where(x => x.IpAddress.Contains(key) || x.User.Username.Contains(key)).OrderByDescending(x => x.Id).Skip(skip * take).Take(take).ToList();
                }
                else
                {
                    log = _context.LoginLogs.Include(x => x.User).ThenInclude(p => p.Rank).OrderByDescending(x => x.Id).Skip(skip * take).Take(take).ToList();
                }


                return Ok(log);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetUserLoginLogs")]
        public async Task<IActionResult> GetUserLoginLogs(int userId)
        {
            try
            {

                var log = _context.LoginLogs.Where(x => x.UserId == userId).OrderByDescending(x => x.Id).ToList();

                return Ok(log);

            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetSetting")]
        public async Task<IActionResult> GetSetting()
        {
            try
            {

                var set = _context.Settings.FirstOrDefault();

                if (set != null && set.Id != null)
                {
                    return Ok(set);
                }
                else
                {
                    Setting sett = new Setting();

                    sett.Rules = "";
                    sett.Privacy = "";
                    sett.IsActive = true;
                    sett.Logo = "";
                    sett.Radio = "";

                    _context.Settings.Add(sett);

                    await _context.SaveChangesAsync();

                    return Ok(sett);
                }
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("UpdateSetting")]
        public async Task<IActionResult> UpdateSetting([FromBody] Setting setting)
        {
            try
            {

                _context.Settings.Update(setting);

                await _context.SaveChangesAsync();

                return Ok(setting);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("CreateMode")]
        public async Task<IActionResult> CreateMode([FromBody] Mode mode)
        {
            try
            {

                _context.Modes.Add(mode);

                await _context.SaveChangesAsync();

                return Ok(mode);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpPost("UpdateMode")]
        public async Task<IActionResult> UpdateMode([FromBody] Mode mode)
        {
            try
            {

                _context.Modes.Update(mode);

                await _context.SaveChangesAsync();

                return Ok(mode);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("DeleteMode")]
        public async Task<IActionResult> DeleteMode(int id)
        {
            try
            {

                var mode = _context.Modes.Where(x => x.Id == id).FirstOrDefault();

                _context.Modes.Remove(mode);

                await _context.SaveChangesAsync();

                return Ok(mode);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("GetAllModes")]
        public async Task<IActionResult> GetAllModes()
        {
            try
            {

                return Ok(_context.Modes.ToList());
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [HttpGet("GetMode")]
        public async Task<IActionResult> GetMode(int id)
        {
            try
            {

                var mode = _context.Modes.Where(x => x.Id == id).FirstOrDefault();

                return Ok(mode);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("IsUserOnline")]
        public async Task<IActionResult> IsUserOnline(int userId)
        {
            try
            {

                var us = _context.ActiveUsers.Where(x => x.UserId == userId).FirstOrDefault();

                return Ok(us);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }



        [HttpGet("GetLivekitToken")]
        public async Task<IActionResult> GetLivekitToken(string username, string room)
        {

            const string URL = "http://78.135.81.56:3000/getToken";
            // const string URL = "https://78.135.81.56/getToken";
            string urlParameters = "?username=" + username + "&room=" + room;


            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(URL);

            // Add an Accept header for JSON format.
            client.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

            // List data response.
            HttpResponseMessage response = client.GetAsync(urlParameters).Result;  // Blocking call! Program will wait here until a response is received or a timeout occurs.

            var responseString = await response.Content.ReadAsStringAsync();

            client.Dispose();

            return Ok(responseString);


            // Make any other calls using HttpClient here.

            // Dispose once all HttpClient calls are complete. This is not necessary if the containing object will be disposed of; for example in this case the HttpClient instance will be disposed automatically when the application terminates so the following call is superfluous.
        }

        [HttpGet("AddUserToBot")]
        public async Task<IActionResult> AddUserToBot(int userId)
        {

            var setting = _context.Settings.FirstOrDefault();
            var mode = _context.Modes.FirstOrDefault();

            Bot bot = new Bot();

            bot.WelcomeMessage = "{username} hoşgeldiin!";
            bot.CreateTime = DateTime.Now;
            bot.IsActive = true;
            bot.RoomId = setting.RoomId;
            bot.LoggedOut = false;
            bot.UserId = userId;
            bot.ModeId = mode.Id;

            _context.Bots.Add(bot);

            await _context.SaveChangesAsync();

            return Ok(bot);
        }

        [HttpGet("RemoveUserFromBot")]
        public async Task<IActionResult> RemoveUserFromBot(int userId)
        {

            var bot = _context.Bots.Where(x => x.UserId == userId).FirstOrDefault();

            _context.Bots.Remove(bot);

            await _context.SaveChangesAsync();

            return Ok(bot);
        }

        [HttpPost("UpdateBot")]
        public async Task<IActionResult> UpdateBot([FromBody] Bot bot)
        {


            var mode = _context.Modes.Where(x => x.Id == bot.ModeId).FirstOrDefault().Name;

            var oldBot = _context.Bots.Where(x => x.Id == bot.Id).Include(y => y.User).ThenInclude(t => t.Rank).FirstOrDefault();

            oldBot.CanSendMessage = bot.CanSendMessage;
            oldBot.ModeId = bot.ModeId;
            oldBot.RoomId = bot.RoomId;
            oldBot.UserId = bot.UserId;
            oldBot.IsPhone = bot.IsPhone;
            oldBot.User.Os = bot.IsPhone == true ? "iPhone" : "Win32";


            oldBot.WelcomeMessage = bot.WelcomeMessage;

            // var user = _context.Users.Where(x => x.Id == bot.UserId).Include(m => m.Rank).FirstOrDefault();

            // oldBot.User.Bio = mode;

            // _context.LoginLogs.Add(new LoginLog{Os = bot.IsPhone == true ? "iPhone" : "Win32",UserId = bot.UserId,IsActive = true,CreateTime = DateTime.Now});

            _context.Users.Update(oldBot.User);

            await _context.SaveChangesAsync();

            if (oldBot.LoggedOut == false)
            {


                var acUser = _context.ActiveUsers.Where(x => x.UserId == oldBot.User.Id).Include(m => m.User).ThenInclude(p => p.Rank).FirstOrDefault();

                await _hub.Clients.All.SendAsync("ReturnChangeMode", "ReturnChangeMode", oldBot.UserId, acUser, mode);

                _context.Bots.Update(oldBot);

                await _context.SaveChangesAsync();


                var active = _context.ActiveUsers.Where(x => x.UserId == oldBot.UserId).FirstOrDefault();

                active.RoomId = oldBot.RoomId;

                _context.ActiveUsers.Update(active);

                var room = _context.Rooms.Where(x => x.Id == oldBot.RoomId).FirstOrDefault();

                room.ActiveCount = _context.ActiveUsers.Where(x => x.RoomId == room.Id).Count();

                _context.Rooms.Update(room);

                await _context.SaveChangesAsync();

                // user = _context.Users.Where(x => x.Id == oldBot.UserId).Include(m => m.Rank).FirstOrDefault();

                room.ActiveCount = _context.ActiveUsers.Where(x => x.RoomId == oldBot.RoomId).Count();

                var bots = _context.Bots.Where(x => x.RoomId == oldBot.RoomId).Include(t => t.User).ToList();

                await _hub.Clients.All.SendAsync("ReturnJoinRoom", "ReturnJoinRoom", oldBot.RoomId, oldBot.UserId, room, oldBot.User);

            }

            return Ok(oldBot);
        }


        [HttpGet("CheckUserBot")]
        public async Task<IActionResult> CheckUserBot(int userId)
        {

            var bot = _context.Bots.Where(x => x.UserId == userId).FirstOrDefault();


            return Ok(bot);
        }

        [HttpGet("ChangeBotStatus")]
        public async Task<IActionResult> ChangeBotStatus(int botId, int status) // ! 0 - Logout / 1 - Login
        {

            var bot = _context.Bots.Where(x => x.Id == botId).Include(m => m.User).ThenInclude(t => t.Rank).FirstOrDefault();

            // var user = _context.Users.Where(x => x.Id == bot.UserId).Include(y => y.Rank).FirstOrDefault();

            if (status == 1)
            {
                var olds = _context.ActiveUsers.Where(x => x.Id == bot.UserId).ToList();

                foreach (var old in olds)
                {
                    _context.ActiveUsers.Remove(old);
                }

                await _context.SaveChangesAsync();

                var mode = _context.Modes.Where(x => x.Id == bot.ModeId).FirstOrDefault();

                // if (bot.User.CanInvisible == true)
                // {
                //     bot.User.Bio = "Görünmez";
                // }
                // else
                // {
                bot.User.Bio = mode.Name;
                // }

                bot.User.IsOnline = true;
                bot.RoomId = bot.RoomId;

                ActiveUser acUs = new ActiveUser();

                acUs.JoinedVoiceChat = false;
                acUs.UserId = (int)bot.UserId;
                acUs.RoomId = bot.RoomId;
                acUs.User = bot.User;

                _context.ActiveUsers.Add(acUs);

                _context.Bots.Update(bot);
                _context.Users.Update(bot.User);

                await _context.SaveChangesAsync();

                await this._hub.Clients.All.SendAsync("ReturnOnline", "ReturnOnline", bot.UserId, acUs);

                bot.LoggedOut = false;
            }
            else
            {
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

                await this._hub.Clients.All.SendAsync("ReturnOffline", "ReturnOffline", bot.UserId);

                bot.LoggedOut = true;
            }

            _context.Bots.Update(bot);

            await _context.SaveChangesAsync();


            return Ok(bot);
        }

        [HttpGet("GetBot")]
        public async Task<IActionResult> GetBot(int id)
        {

            var bot = _context.Bots.Where(x => x.Id == id).Include(m => m.User).FirstOrDefault();

            return Ok(bot);

        }

        [HttpGet("GetAllBots")]
        public async Task<IActionResult> GetAllBots(int id)
        {

            var bot = _context.Bots.Include(m => m.User).OrderByDescending(t => t.Id).Include(t => t.Mode).Include(y => y.Room).ToList();

            return Ok(bot);

        }

        [HttpGet("CheckMuteUser")]
        public async Task<IActionResult> CheckMuteUser(int roomId, int userId)
        {

            var mute = _context.MutedUsers.Where(x => x.RoomId == roomId && x.UserId == userId).FirstOrDefault();

            return Ok(mute);

        }

        [HttpGet("GetMyMutedRooms")]
        public async Task<IActionResult> GetMyMutedRooms(int userId)
        {

            var mutes = _context.MutedUsers.Where(x => x.UserId == userId).ToList();

            return Ok(mutes);

        }

        [HttpPost("GetIPActiveUsers")]
        public async Task<IActionResult> GetIPActiveUsers([FromBody] IpAddressDto dto)
        {

            var mutes = _context.ActiveUsers.Where(x => x.IpAddress == dto.IpAddress).ToList();

            return Ok(mutes);

        }

































































        [HttpPost("UploadImage")]
        public async Task<IActionResult> UploadImage()
        {
            try
            {
                var file = Request.Form.Files[0];
                Console.WriteLine(file.FileName);
                string[] sonuc = file.FileName.Split('.');

                var dsa = Request.Form;
                var folderName = Path.Combine("Content", "Images");
                var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                var fileName = DateTime.Now.Millisecond.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + "." + sonuc.Last().ToString();
                // var fileName = DateTime.Now.Millisecond.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + "." + file.FileName;
                var fullPath = Path.Combine(pathToSave, fileName);
                var dbPath = Path.Combine(folderName, fileName);
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                return Ok(Request.Scheme + "://" + Request.Host + "/images/" + fileName);

            }
            catch (Exception e)
            {

                return BadRequest(e);
            }

        }
    }
}

// await _hub.Clients.All.SendAsync("ReturnFinishGame", "ReturnFinishGame", lobby);

