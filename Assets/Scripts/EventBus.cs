//--  Includes  --//
using System;
using System.Collections.Generic;
using UnityEngine;

//--  Local  --//


public enum EventType
{
	OnStartGame,
	OnLoseBall,
	OnLoseGame,
	OnUpdatePoints,
	OnUpdateMultiplier,
	OnUpdateLives,
	DropTargetHit,
	ResetDropTargets,
}



public static class EventBus
{

	public static Dictionary<EventType, Delegate> eventTable = new();


	public static void Raise(EventType eventType)
	{
		if (!eventTable.TryGetValue(eventType, out var del)) return;
		(del as Action)?.Invoke();
	}


	public static void Raise<T>(EventType eventType, T arg)
	{
		if (!eventTable.TryGetValue(eventType, out var action)) return;
		action?.DynamicInvoke(arg);
	}



	public static void Register(EventType eventType, Action onEvent)
	{
		if (eventTable.ContainsKey(eventType)) eventTable[eventType] = Delegate.Combine(eventTable[eventType], onEvent);
		else eventTable[eventType] = onEvent;
	}


	public static void Register<T>(EventType eventType, Action<T> onEvent)
	{
		if (eventTable.ContainsKey(eventType)) eventTable[eventType] = Delegate.Combine(eventTable[eventType], onEvent);
		else eventTable[eventType] = onEvent;
	}




	public static void Unregister(EventType eventType, Action onEvent)
	{
		if (eventTable.ContainsKey(eventType)) eventTable[eventType] = Delegate.Remove(eventTable[eventType], onEvent);
	}


	public static void Unregister<T>(EventType eventType, Action<T> onEvent)
	{
		if (eventTable.ContainsKey(eventType)) eventTable[eventType] = Delegate.Remove(eventTable[eventType], onEvent);
	}




}
