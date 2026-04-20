using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [HideInInspector] public CharacterManager.Faction faction { protected set; get; }
    [HideInInspector] public List<Model> party { protected set; get; }

    [HideInInspector] public PlayerMovement movement { protected set; get; }

    [HideInInspector] public int activeCharacterIndex { protected set; get; }
    [HideInInspector] public int relatedCharacterIndex { protected set; get; }

    [HideInInspector] public List<int> activeCharacters { protected set; get; }


    protected int leaderIndex;
    protected int deploymentArea;

    public Player()
    {
        party = new List<Model>();
        Initialize();
    }

    public Player(List<Character> characters)
    {
        party = new List<Model>();
        int i = 0;
        foreach (Character c in characters)
        {
            party.Add(new Model(c, i++));
        }

        leaderIndex = 0;

        Initialize();
    }

    protected void Initialize()
    {
        ResetRound();
    }

    public void SetFaction(CharacterManager.Faction faction) { this.faction = faction;}
    public void SetLeader(int leaderIndex) { this.leaderIndex = leaderIndex;}
    public void SetDeploymentArea(int areaIndex) { deploymentArea = areaIndex;}
    public void SetMovement(PlayerMovement movement) { this.movement = movement; }
    public void AddCharacter(Model character)
    {
        if (party == null) party = new List<Model>();

        party.Add(character);
    }
    public void RemoveCharacter(Model character) { party.Remove(character);}
    public Model GetLeader() { return party[leaderIndex];} 
    public void SetActiveCharacter(int index) { activeCharacterIndex = index;}
    public Model GetActiveModel() { return party[activeCharacterIndex];}
    public bool IsOneOfTheActiveCharacters(int index) { return activeCharacters.Contains(index);}
    public void SetRelatedCharacter(int index) { relatedCharacterIndex = index;}
    public void AddActiveCharacter(int index) 
    {
        SetActiveCharacter(index);
        activeCharacters.Add(index);
        GetActiveModel().SetActivated(true);
    }

    public virtual void ResetRound()
    {
        foreach (Model m in party)
            m.SetAction(Model.PlayerAction.None);
        SetActiveCharacter(-1);
        SetRelatedCharacter(-1);
        activeCharacters = new List<int>();
        ResetActivations();
    }

    public virtual void ResetActivations()
    {
        foreach (Model m in party)
            m.SetActivated(false);
    }

    public int GetTotalActivationPoints()
    {
        int totalActivationPoints = 0;
        foreach (Model m in party)
            totalActivationPoints += m.currentActivationPoints;

        return totalActivationPoints;
    }

    public bool IsOutOfGame()
    {
        bool modelsLeft = false;
        foreach(Model m in party)
            if (m.state != Model.State.DEAD && m.state != Model.State.INCAPACITATED)
                modelsLeft = true;
        return !modelsLeft;
    }
    public bool HasActivatableModel()
    {
        bool hasActivatable = false;
        foreach (Model m in party)
            if (m.state != Model.State.INCAPACITATED && m.currentActivationPoints > 0)
                hasActivatable = true;
        return hasActivatable;
    }
    public bool HasModelOtherThanCurrent()
    {
        bool has = false;
        foreach (Model m in party)
            if (m.state != Model.State.DEAD && m != GetActiveModel())
                has = true;
        return has;
    }
    public bool CanStillReact()
    {
        return activeCharacters.Count < party.Count;
    }
    public void CheckForBrokenMorale()
    {
        int aliveModelsCount = 0;
        foreach (Model m in party)
            if (m.state != Model.State.DEAD) aliveModelsCount++;

        if (aliveModelsCount < (party.Count / 2.0f))
            foreach (Model m in party)
                if (m.state != Model.State.DEAD && m.state != Model.State.INCAPACITATED)
                    m.SetState(Model.State.PANICKED);
    }

    public bool IsActiveModelPanicked()
    {
        return party[activeCharacterIndex].state == Model.State.PANICKED ||
               party[activeCharacterIndex].state == Model.State.DEAD;
    }
    
    public bool IsAnyPerforming(Model.PlayerAction action)
    {
        bool performing = false;
        foreach (Model m in party)
            if (m.action == action)
                performing = true;
        return performing;
    }
    
    public enum PlayerMovement
    {
        Idle,
        Walk,
        Run,
    }
}