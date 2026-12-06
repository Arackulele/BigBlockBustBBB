using System;
using System.Collections.Generic;
using UnityEngine;

public class EffectsManager : GameModifier
{
    public void PlayAudio(List<AudioClip> audioClips)
    {
        if (audioClips == null || audioClips.Count == 0)
            return;

        AudioClip clip = audioClips[UnityEngine.Random.Range(0, audioClips.Count)];
        if (clip == null)
            return;

        GameObject audioObject = GameObject.Instantiate(AssetLoader.Instance.AudioSourceTemplate);
        AudioSource audioSource = audioObject.GetComponent<AudioSource>();

        audioSource.clip = clip;
        audioSource.Play();
        GameObject.Destroy(audioObject, clip.length);
    }

    private void ControlComboParticles()
    {
        ParticleSystem comboparticles = AssetLoader.Instance.ComboParticles;
        comboparticles.startColor = ThemerScript.Instance.CurrentTheme.TotalScoreTextColor;

        if (ScoreManagement.Instance.Combo == 1)
        {
            comboparticles.Stop();
            Debug.Log("Stopped Particles");
        }
        else
        {
            if (!comboparticles.isPlaying) comboparticles.Play();
            var em = comboparticles.emission;
            em.rateOverTime = ScoreManagement.Instance.Combo / 2;
            var ma = comboparticles.main;
            ma.startSpeed = new ParticleSystem.MinMaxCurve(1f + (ScoreManagement.Instance.Combo / 10f),
                2f + (ScoreManagement.Instance.Combo / 6f));
        }
    }

    public override float LineClearModifier(List<Vector2Int> clearedBlocks, int clearCountRows, int clearCountCollumns, int clearCountMisc)
    {
        ParticleSystem lineclearparticles = AssetLoader.Instance.LineClearParticles;
        lineclearparticles.startColor = ThemerScript.Instance.CurrentTheme.TotalScoreTextColor;
        lineclearparticles.Play();
        PlayAudio(AssetLoader.Instance.LineClearSounds);
        return 0;
    }

    public override int ComboGainMultiplier()
    {
        ControlComboParticles();
        return 0;
    }

    public override void OnMultReset(int PreviousMult)
    {
        ControlComboParticles();
    }

    public override void OnStageCleared()
    {
        ControlComboParticles();
    }

    public override int BlockPlaceModifier(List<Vector2Int> placedPositions, UnplacedBlockScript block)
    {
        PlayAudio(AssetLoader.Instance.BlockPlaceSounds);
        return 0;
    }
}
