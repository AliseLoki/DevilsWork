using Assets.MyLearnProject.Scripts.Infrastructure.Audio;
using Assets.MyLearnProject.Scripts.PopUps;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.PlayerScripts
{
    public class PopUpInteractor
    {
        private readonly AudioSystem _audio;

        public event Action SkullIsPicked;
        public event Action HeartIsPicked;

        public PopUpInteractor(AudioSystem audio)
        {
            _audio = audio;
        }

        //public void StartSpeedUp()
        //{
        //    _speedUpRoutine ??= StartCoroutine(SpeedUpRoutine());
        //}

        //public void PickUpSkull()
        //{
        //    SkullIsPicked?.Invoke();
        //}

        //public void PickUpHeart()
        //{
        //    HeartIsPicked?.Invoke();
        //}

        //private IEnumerator SpeedUpRoutine()
        //{
        //    _particleSystem.Play();
        //    _moveSpeed = _baseSpeed * _speedModifier;
        //    _playerAnimator.SetFlySpeed(_speedModifier);
        //    yield return new WaitForSeconds(_speedUpDuration);
        //    _moveSpeed = _baseSpeed;
        //    _playerAnimator.SetFlySpeed(1);
        //    _speedUpRoutine = null;
        //    _particleSystem.Stop();
        //}

        //private void PickUpPopUp(PopUp popUp)
        //{
        //    _audio.PlaySoundEffect(popUp.PickUpSound, popUp.Volume);
        //    popUp.Use(this);
        //}
    }
}
