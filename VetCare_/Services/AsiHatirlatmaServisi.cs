using System.Net;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using VetCare.Data;

namespace VetCare_.Services
{
    public class AsiHatirlatmaServisi : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _config;
        private readonly ILogger<AsiHatirlatmaServisi> _logger;

        public AsiHatirlatmaServisi(IServiceScopeFactory scopeFactory,
            IConfiguration config, ILogger<AsiHatirlatmaServisi> logger)
        {
            _scopeFactory = scopeFactory;
            _config = config;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Gonder(stoppingToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogError(ex, "Aşı hatırlatması gönderilemedi.");
                }

                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }

        private async Task Gonder(CancellationToken token)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<VetCareDbContext>();

            var bugun = DateTime.Today;
            var sinir = bugun.AddDays(3);

            var asilar = await db.Asilar
                .Include(x => x.Pet)
                .ThenInclude(x => x!.Owner)
                .Where(x => x.SonrakiAsiTarihi >= bugun &&
                            x.SonrakiAsiTarihi <= sinir &&
                            (x.HatirlatilanTarih == null ||
                             x.HatirlatilanTarih != x.SonrakiAsiTarihi))
                .ToListAsync(token);

            using var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(_config["Mail:Adres"], _config["Mail:Sifre"])
            };

            foreach (var asi in asilar)
            {
                var sahip = asi.Pet?.Owner;

                if (string.IsNullOrWhiteSpace(sahip?.Email))
                    continue;

                using var mesaj = new MailMessage(
                    _config["Mail:Adres"]!,
                    sahip.Email,
                    "VetCare Aşı Hatırlatması",
                    $"Merhaba {sahip.FullName},\n\n{asi.Pet!.Name} için {asi.AsiAdi} aşısının tarihi: {asi.SonrakiAsiTarihi:dd.MM.yyyy}.\n\nVetCare Veteriner Kliniği");

                await smtp.SendMailAsync(mesaj, token);

                asi.HatirlatilanTarih = asi.SonrakiAsiTarihi;
                await db.SaveChangesAsync(token);
            }
        }
    }
}