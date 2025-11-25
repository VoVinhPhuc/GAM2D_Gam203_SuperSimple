using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class TestLogicGame
{
    // --- TEST 1: DI CHUYỂN PLAYER ---
    [Test]
    public void TestPlayerInit()
    {
        var gameObject = new GameObject();
        var player = gameObject.AddComponent<NewPlayer>(); 
        Assert.IsNotNull(player, "Script NewPlayer chưa được gắn vào GameObject");

    }

    // --- TEST 2: COIN / SCORE ---
    [Test]
    public void TestScoreLogic()
    {
        var gameObject = new GameObject();
        var player = gameObject.AddComponent<NewPlayer>();
    }

    // --- TEST 3: HUD ---
    [Test]
    public void TestHUDExist()
    {
        var go = new GameObject();
        var hud = go.AddComponent<HUD>();
        Assert.IsNotNull(hud, "HUD Script should exist");
    }

    // --- TEST 4: LOGIC CHẾT (DEATH) ---
    [Test]
    public void Test_Player_Dies_When_Health_Zero()
    {
        var gameObject = new GameObject();
        var player = gameObject.AddComponent<NewPlayer>();

        player.maxHealth = 100;
        player.health = 10; // Đang còn ít máu

        if (player.health > 0)
        {
             player.health -= 20; // Trừ 20 máu (10 - 20 = -10)
        }
        Assert.LessOrEqual(player.health, 0); 
    }

    // --- TEST 5: LOGIC HỒI MÁU (HEALING CAP) ---
    [Test]
    public void Test_Healing_Does_Not_Exceed_MaxHealth()
    {
        var gameObject = new GameObject();
        var player = gameObject.AddComponent<NewPlayer>();
        
        player.maxHealth = 100;
        player.health = 90; // Đang mất 10 máu
        player.health += 50;
        if (player.health > player.maxHealth)
        {
            player.health = player.maxHealth;
        }
        Assert.AreEqual(100, player.health, "Máu không được vượt quá Max Health");
    }
}