using System.Collections;
using System.Collections.Generic;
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
