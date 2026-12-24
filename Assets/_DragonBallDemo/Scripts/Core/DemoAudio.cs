using TMPro;
using UnityEngine;

namespace DragonBallDemo
{
    public class DemoAudio : MonoBehaviour
    {
        [SerializeField] private DemoCatalogData _catalog;
        [SerializeField] private AudioSource _music;
        [SerializeField] private AudioSource _sfx;
        [SerializeField] private TMP_Text _txtMusic;
        [SerializeField] private string _homeMusic = "bg/home.ogg";
        [SerializeField] private string _clickSound = "ui/clickBtnPressed.ogg";
        [SerializeField] private float _musicVolume = 0.35f;

        bool _musicOn = true;
        bool _paused;

        // bật nhạc nền màn hình chính của game
        public void StartClass()
        {
            _music.loop = true;
            _music.volume = _musicVolume;
            _music.clip = _catalog.GetAudio(_homeMusic);
            if (!_music.clip) Debug.LogWarning("[DragonBallDemo] Không có nhạc nền " + _homeMusic);
            Refresh();
        }

        // tiếng bấm nút gốc của game
        public void PlayClick() => PlaySfx(_clickSound);

        // phát một âm thanh trong catalog theo đường dẫn, ví dụ ui/getReward.ogg
        public void PlaySfx(string path)
        {
            AudioClip clip = _catalog.GetAudio(path);
            if (clip) _sfx.PlayOneShot(clip);
        }

        // bật hoặc tắt nhạc nền
        public void OnClickMusic()
        {
            _musicOn = !_musicOn;
            Refresh();
        }

        // tạm dừng nhạc nền khi đang nghe thử một file âm thanh khác
        public void PauseMusic(bool pause)
        {
            _paused = pause;
            Refresh();
        }

        // áp trạng thái bật/tắt/tạm dừng lên nguồn nhạc và nhãn nút
        void Refresh()
        {
            bool play = _musicOn && !_paused && _music.clip;
            if (play && !_music.isPlaying) _music.Play();
            else if (!play && _music.isPlaying) _music.Pause();
            if (_txtMusic) _txtMusic.SetText(_musicOn ? "Nhạc nền: bật" : "Nhạc nền: tắt");
        }
    }
}
