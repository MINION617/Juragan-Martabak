using UnityEngine;
using UnityEngine.SceneManagement;

// Meja depan (scene GamePlay) dan dapur (scene DapurTelur) berjalan bersamaan: dapur dimuat additive saat GamePlay dibuka,
// lalu hanya disembunyikan/ditampilkan supaya martabak di wajan tetap matang & pelanggan tetap menunggu saat pemain pindah.
public class Stasiun : MonoBehaviour
{
    [SerializeField] string sceneDapur = "DapurTelur";

    public static Stasiun I { get; private set; }
    public bool DiDapur { get; private set; }

    void Awake()
    {
        I = this;
        if (!SceneManager.GetSceneByName(sceneDapur).isLoaded) SceneManager.LoadScene(sceneDapur, LoadSceneMode.Additive);
    }

    void OnDestroy() { if (I == this) I = null; }
    void Start() => Tampilkan(false);

    public void KeDapur() => Tampilkan(true);
    public void KeMeja() => Tampilkan(false);

    void Tampilkan(bool diDapur)
    {
        if (PeganganDapur.I != null) PeganganDapur.I.Batal();   // yang sedang dipegang dikembalikan dulu
        DiDapur = diDapur;
        if (Dapur.I != null) Dapur.I.Tampilkan(diDapur);   // dapur yang baru selesai dimuat mengatur dirinya sendiri di Start
    }
}
