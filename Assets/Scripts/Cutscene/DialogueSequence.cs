using System;
using System.Collections.Generic;
using UnityEngine;

// Data cutscene dialog (mis. pembuka Hari 1). Dibuat otomatis lewat menu
// "Juragan Martabak/Generate Opening Dialogue Asset", lalu bebas diedit di Inspector.

public enum Speaker { PakKumis, Abah, Pelanggan, Pemain }   // Pelanggan/Pemain: warna tag nama di DialogCerita

// Masuk dijalankan SEBELUM baris tampil; keluar dijalankan SETELAH baris ditutup.
public enum StageAction { None, EnterFromRight, ExitToRight, EnterFromLeft, ExitToLeft }

// Set frame wajah dari DataPelanggan tokoh: Tenang = baris 1 sheet, Senang = baris 2, Kesal = baris 3.
public enum RautCutscene { Tenang, Senang, Kesal }

// Gerak badan prosedural (dipakai bila slot tokoh tidak punya Animator).
public enum GerakCutscene { None, Kaget, Condong, Lompat, Tertawa, Goyang, Angguk, Miring, Geleng, Menghela }

[Serializable]
public class DialogueLine
{
    public Speaker speaker;
    public string speakerDisplayName;
    [Tooltip("Nama trigger Animator (dikirim bila slot tokoh punya Animator dengan parameter ini) — juga label pose dari naskah.")]
    public string animationTrigger;
    public Sprite moodIcon;
    [Tooltip("Suara blip per huruf. Kosong = blip bawaan (dibuat otomatis) dengan nada sesuai tokoh.")]
    public AudioClip voiceCueSfx;
    [Tooltip("SFX sekali di awal baris (ketukan, tepuk tangan, tawa...). Opsional.")]
    public AudioClip customSfx;
    [TextArea(2, 5)] public string dialogueText;
    public StageAction stageAction;

    [Header("Pose sprite (tanpa Animator)")]
    public RautCutscene raut;
    [Tooltip("Setelah selesai bicara, tahan frame mata terpejam (kedip / kedipSenang / kedipKesal).")]
    public bool pejamSetelahBicara;
    public GerakCutscene gerak;
}

[CreateAssetMenu(menuName = "Juragan Martabak/Dialogue Sequence")]
public class DialogueSequence : ScriptableObject
{
    public string sequenceId = "opening_day1";
    public List<DialogueLine> lines = new List<DialogueLine>();
    [Tooltip("Akhir cutscene: layar gelap sebentar lalu terang ke tampilan gameplay.")]
    public bool fadeToGameplayOnEnd = true;
}
