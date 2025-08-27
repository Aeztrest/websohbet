using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace websocketbackend.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<RoomMessage> RoomMessages { get; set; }
        public DbSet<PrivateChat> PrivateChats { get; set; }
        public DbSet<PrivateMessage> PrivateMessages { get; set; }
        public DbSet<BlockedUser> BlockedUsers { get; set; }
        public DbSet<ReportUser> ReportUsers { get; set; }
        public DbSet<ReportMessage> ReportMessages { get; set; }
        public DbSet<InvisibleUser> InvisibleUsers { get; set; }
        public DbSet<UserComment> UserComments { get; set; }
        public DbSet<FavoriteUser> FavoriteUsers { get; set; }
        public DbSet<FavoriteRoom> FavoriteRooms { get; set; }
        public DbSet<BadWord> BadWords { get; set; }
        public DbSet<Radio> Radios { get; set; }
        public DbSet<Rank> Ranks { get; set; }
        public DbSet<RankedUser> RankedUsers { get; set; }
        public DbSet<BannedAddress> BannedAddresses { get; set; }
        public DbSet<LoginLog> LoginLogs { get; set; }
        public DbSet<AdminLog> AdminLogs { get; set; }
        public DbSet<ActiveUser> ActiveUsers { get; set; }
        public DbSet<Setting> Settings { get; set; }
        public DbSet<Mode> Modes { get; set; }
        public DbSet<AdminMessage> AdminMessages { get; set; }
        public DbSet<Bot> Bots { get; set; }
        public DbSet<MutedUser> MutedUsers { get; set; }

    }
}
