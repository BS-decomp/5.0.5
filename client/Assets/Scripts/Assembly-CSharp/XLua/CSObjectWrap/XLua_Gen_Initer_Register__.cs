using System.Collections;
using System.Collections.Generic;
using Tutorial;
using UnityEngine;
using XLuaTest;

namespace XLua.CSObjectWrap
{
	public class XLua_Gen_Initer_Register__
	{
		static XLua_Gen_Initer_Register__()
		{
			LuaEnv.AddIniter((LuaEnv luaenv, ObjectTranslator translator) =>
			{
				translator.DelayWrapLoader(typeof(LuaBehaviour), LuaBehaviourWrap.__Register);
				translator.DelayWrapLoader(typeof(Pedding), XLuaTestPeddingWrap.__Register);
				translator.DelayWrapLoader(typeof(MyStruct), XLuaTestMyStructWrap.__Register);
				translator.DelayWrapLoader(typeof(MyEnum), XLuaTestMyEnumWrap.__Register);
				translator.DelayWrapLoader(typeof(NoGc), XLuaTestNoGcWrap.__Register);
				translator.DelayWrapLoader(typeof(Coroutine_Runner), Coroutine_RunnerWrap.__Register);
				translator.DelayWrapLoader(typeof(WaitForSeconds), UnityEngineWaitForSecondsWrap.__Register);
				translator.DelayWrapLoader(typeof(WWW), UnityEngineWWWWrap.__Register);
				translator.DelayWrapLoader(typeof(Foo1Parent), Foo1ParentWrap.__Register);
				translator.DelayWrapLoader(typeof(Foo2Parent), Foo2ParentWrap.__Register);
				translator.DelayWrapLoader(typeof(Foo1Child), Foo1ChildWrap.__Register);
				translator.DelayWrapLoader(typeof(Foo2Child), Foo2ChildWrap.__Register);
				translator.DelayWrapLoader(typeof(Foo), FooWrap.__Register);
				translator.DelayWrapLoader(typeof(FooExtension), FooExtensionWrap.__Register);
				translator.DelayWrapLoader(typeof(object), SystemObjectWrap.__Register);
				translator.DelayWrapLoader(typeof(Object), UnityEngineObjectWrap.__Register);
				translator.DelayWrapLoader(typeof(Vector2), UnityEngineVector2Wrap.__Register);
				translator.DelayWrapLoader(typeof(Vector3), UnityEngineVector3Wrap.__Register);
				translator.DelayWrapLoader(typeof(Vector4), UnityEngineVector4Wrap.__Register);
				translator.DelayWrapLoader(typeof(Quaternion), UnityEngineQuaternionWrap.__Register);
				translator.DelayWrapLoader(typeof(Color), UnityEngineColorWrap.__Register);
				translator.DelayWrapLoader(typeof(Ray), UnityEngineRayWrap.__Register);
				translator.DelayWrapLoader(typeof(Bounds), UnityEngineBoundsWrap.__Register);
				translator.DelayWrapLoader(typeof(Ray2D), UnityEngineRay2DWrap.__Register);
				translator.DelayWrapLoader(typeof(Time), UnityEngineTimeWrap.__Register);
				translator.DelayWrapLoader(typeof(GameObject), UnityEngineGameObjectWrap.__Register);
				translator.DelayWrapLoader(typeof(Component), UnityEngineComponentWrap.__Register);
				translator.DelayWrapLoader(typeof(Behaviour), UnityEngineBehaviourWrap.__Register);
				translator.DelayWrapLoader(typeof(Transform), UnityEngineTransformWrap.__Register);
				translator.DelayWrapLoader(typeof(Resources), UnityEngineResourcesWrap.__Register);
				translator.DelayWrapLoader(typeof(TextAsset), UnityEngineTextAssetWrap.__Register);
				translator.DelayWrapLoader(typeof(Keyframe), UnityEngineKeyframeWrap.__Register);
				translator.DelayWrapLoader(typeof(AnimationCurve), UnityEngineAnimationCurveWrap.__Register);
				translator.DelayWrapLoader(typeof(AnimationClip), UnityEngineAnimationClipWrap.__Register);
				translator.DelayWrapLoader(typeof(MonoBehaviour), UnityEngineMonoBehaviourWrap.__Register);
				translator.DelayWrapLoader(typeof(ParticleSystem), UnityEngineParticleSystemWrap.__Register);
				translator.DelayWrapLoader(typeof(SkinnedMeshRenderer), UnityEngineSkinnedMeshRendererWrap.__Register);
				translator.DelayWrapLoader(typeof(Renderer), UnityEngineRendererWrap.__Register);
				translator.DelayWrapLoader(typeof(List<int>), SystemCollectionsGenericList_1_SystemInt32_Wrap.__Register);
				translator.DelayWrapLoader(typeof(Debug), UnityEngineDebugWrap.__Register);
				translator.DelayWrapLoader(typeof(BaseClass), TutorialBaseClassWrap.__Register);
				translator.DelayWrapLoader(typeof(TestEnum), TutorialTestEnumWrap.__Register);
				translator.DelayWrapLoader(typeof(DrivenClass), TutorialDrivenClassWrap.__Register);
				translator.DelayWrapLoader(typeof(DrivenClass.TestEnumInner), TutorialDrivenClassTestEnumInnerWrap.__Register);
				translator.DelayWrapLoader(typeof(Calc), TutorialCalcWrap.__Register);
				translator.DelayWrapLoader(typeof(DrivenClassExtensions), TutorialDrivenClassExtensionsWrap.__Register);
				translator.AddInterfaceBridgeCreator(typeof(InvokeLua.ICalc), InvokeLuaICalcBridge.__Create);
				translator.AddInterfaceBridgeCreator(typeof(IExchanger), XLuaTestIExchangerBridge.__Create);
				translator.AddInterfaceBridgeCreator(typeof(IEnumerator), SystemCollectionsIEnumeratorBridge.__Create);
				translator.AddInterfaceBridgeCreator(typeof(CSCallLua.ItfD), CSCallLuaItfDBridge.__Create);
			});
		}
	}
}
