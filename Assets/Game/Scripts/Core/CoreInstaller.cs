using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using Zenject;

namespace Game.Core
{
   public class CoreInstaller : MonoInstaller<CoreInstaller>
   {
       public override void InstallBindings()
       {
           BindInputService();
       }
   
       private void BindInputService()
       {
           Container
               .BindInterfacesAndSelfTo<InputService>()
               .AsSingle()
               .NonLazy();
       }
   }
 
}
