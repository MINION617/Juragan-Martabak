using UnityEngine;
using UnityEngine.SceneManagement;

public enum LokasiStasiun
{
    MejaDepan = 0,
    DapurTelur = 1,
    DapurManis = 2
}

// Meja depan (scene GamePlay), Dapur Telur (scene DapurTelur), dan Dapur Manis (scene DapurManis) berjalan bersamaan:
// kedua dapur dimuat additive saat GamePlay dibuka, lalu disembunyikan/ditampilkan lewat CanvasGroup supaya
// proses memasak di wajan & kesabaran pelanggan tetap sinkron saat berpindah station.
public class Stasiun : MonoBehaviour
{
    [SerializeField] string sceneDapur = "DapurTelur";
    [SerializeField] string sceneDapurManis = "DapurManis";

    public static Stasiun I { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => I = null;

    public LokasiStasiun Lokasi { get; private set; } = LokasiStasiun.MejaDepan;
    public bool DiDapur => Lokasi != LokasiStasiun.MejaDepan;
    public bool DiDapurTelur => Lokasi == LokasiStasiun.DapurTelur;
    public bool DiDapurManis => Lokasi == LokasiStasiun.DapurManis;

    // Pelanggan yang pesanannya sedang dibuka/dikerjakan saat masuk ke dapur.
    public Pelanggan PelangganAktif { get; private set; }

    void Awake()
    {
        I = this;
        if (!string.IsNullOrEmpty(sceneDapur) && !SceneManager.GetSceneByName(sceneDapur).isLoaded)
        {
            SceneManager.LoadScene(sceneDapur, LoadSceneMode.Additive);
        }
        if (!string.IsNullOrEmpty(sceneDapurManis) && !SceneManager.GetSceneByName(sceneDapurManis).isLoaded)
        {
            SceneManager.LoadScene(sceneDapurManis, LoadSceneMode.Additive);
        }
    }

    void OnDestroy() { if (I == this) I = null; }
    void Start() => AturLokasi(LokasiStasiun.MejaDepan);

    // Dipanggil oleh TombolKeDapur di kasir depan: otomatis mengarahkan ke Dapur Telur atau Dapur Manis
    // sesuai pesanan aktif pelanggan yang sedang menunggu.
    public void KeDapur()
    {
        var target = AntreanPelanggan.I != null ? AntreanPelanggan.I.PelangganDibuat : null;
        PelangganAktif = target;
        if (target != null && target.Pesanan != null && target.Pesanan.jenis == JenisMartabak.Manis)
        {
            AturLokasi(LokasiStasiun.DapurManis);
        }
        else
        {
            AturLokasi(LokasiStasiun.DapurTelur);
        }
    }

    public void KeDapurTelur()
    {
        if (AntreanPelanggan.I != null)
        {
            PelangganAktif = AntreanPelanggan.I.PelangganUntukDapur(JenisMartabak.Telur);
        }
        AturLokasi(LokasiStasiun.DapurTelur);
    }

    public void KeDapurManis()
    {
        if (AntreanPelanggan.I != null)
        {
            PelangganAktif = AntreanPelanggan.I.PelangganUntukDapur(JenisMartabak.Manis);
        }
        AturLokasi(LokasiStasiun.DapurManis);
    }

    public void KeMeja() => AturLokasi(LokasiStasiun.MejaDepan);

    void AturLokasi(LokasiStasiun tujuan)
    {
        if (PeganganDapur.I != null) PeganganDapur.I.Batal();
        if (ToppingPrepManager.Instance != null) ToppingPrepManager.Instance.LepasTopping();

        Lokasi = tujuan;
        if (Dapur.I != null) Dapur.I.Tampilkan(tujuan == LokasiStasiun.DapurTelur);
        if (DapurManis.I != null) DapurManis.I.Tampilkan(tujuan == LokasiStasiun.DapurManis);
    }
}
