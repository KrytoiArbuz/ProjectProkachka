using System.Collections;
using System.Collections.Generic;
using Game.Scripts.Gameplay;
using Game.Scripts.Gameplay.Views;
using UnityEngine;
using Zenject;

public class GamePlayInstaller : MonoInstaller<GamePlayInstaller>
{
    [SerializeField] private GameObject _characterPrefab;
    [SerializeField] Transform _spawnPoint;

    public override void InstallBindings()
    {
        BindCharacterView();
        BindCharacterMover();
        BindCharacterInteractor();
    }

    private void BindCharacterInteractor()
    {
        Container
            .BindInterfacesAndSelfTo<CharacterInteractor>()
            .AsSingle()
            .NonLazy();
    }

    private void BindCharacterMover()
    {
        Container
            .BindInterfacesAndSelfTo<CharacterMover>()
            .AsSingle()
            .NonLazy();
    }

    private void BindCharacterView()
    {
        Container
            .Bind<CharacterView>()
            .FromComponentInNewPrefab(_characterPrefab)
            .UnderTransform(_spawnPoint)
            .AsSingle()
            .NonLazy();
    }
    
}
