/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: BranchConectionState
 */

using System.Collections;
using UnityEngine;

/// <summary>
/// Manages connection states and visual animations of a branch.
/// </summary>
public struct BranchConectionState
{
    /// <summary>
    /// Stores the current connection state of each branch node.
    /// </summary>
    public NodeComponentConectionStates[] nodeConectionStates;

    /// <summary>
    /// Stores the connection states currently displayed by the animation.
    /// </summary>
    public NodeComponentConectionStates[] animationStates;

    /// <summary>
    /// Stores the material properties used to control the branch appearance.
    /// </summary>
    public MaterialPropertyBlock materialPropertyBlock;

    /// <summary>
    /// The renderer used to display the branch.
    /// </summary>
    public Renderer renderer;

    private Coroutine _coroutine;
    private MonoBehaviour _coroutineRunner;
    private float _animDuration;

    /// <summary>
    /// Initializes the branch connection state and its visual representation.
    /// </summary>
    /// <param name="obj">The GameObject containing the branch renderer.</param>
    /// <param name="animDuration">The duration of connection state animations in seconds.</param>
    /// <param name="coroutineRunner">The MonoBehaviour used to run animation coroutines.</param>
    public void InitBranchConectionState(GameObject obj, float animDuration, MonoBehaviour coroutineRunner)
    {
        _coroutineRunner = coroutineRunner;
        _animDuration = animDuration;
        renderer = obj.GetComponent<Renderer>();
        _coroutine = null;
        materialPropertyBlock = new MaterialPropertyBlock();

        nodeConectionStates = new NodeComponentConectionStates[4];
        animationStates = new NodeComponentConectionStates[4];
        for(int i = 0; i < 4; i++)
        {
            nodeConectionStates[i] = NodeComponentConectionStates.EMPTY;
            animationStates[i] = NodeComponentConectionStates.EMPTY;
            materialPropertyBlock.SetColor("_Color_" + i, nodeConectionStates[i].ToColor());
        }
        renderer.SetPropertyBlock(materialPropertyBlock);
    }

    /// <summary>
    /// Updates the connection states of the branch nodes.
    /// </summary>
    /// <param name="branchConnected">Connection states of the individual branches.</param>
    /// <param name="nodeConnected">Optional connection state of the main node. If null, its current state remains unchanged.</param>
    /// <param name="type">The type of branch determining how connection states are assigned.</param>
    public void UpdateConectionState(bool[] branchConnected, bool? nodeConnected, NodeType type)
    {
        nodeConectionStates[1] = branchConnected[0]? NodeComponentConectionStates.PLACED_COMPONENT : NodeComponentConectionStates.EMPTY;
        nodeConectionStates[3] = branchConnected[1]? NodeComponentConectionStates.PLACED_COMPONENT : NodeComponentConectionStates.EMPTY;
        switch(type)
        {
            case NodeType.BRANCH_OUT:
                if(nodeConnected != null ) nodeConectionStates[0] = nodeConnected.Value? NodeComponentConectionStates.PLACED_COMPONENT : NodeComponentConectionStates.EMPTY;
                nodeConectionStates[2] = branchConnected[2]? NodeComponentConectionStates.PLACED_COMPONENT : NodeComponentConectionStates.EMPTY;
            break;
            case NodeType.BRANCH_IN:
                nodeConectionStates[0] = branchConnected[2]? NodeComponentConectionStates.PLACED_COMPONENT : NodeComponentConectionStates.EMPTY;
                if(nodeConnected != null ) nodeConectionStates[2] = nodeConnected.Value? NodeComponentConectionStates.PLACED_COMPONENT : NodeComponentConectionStates.EMPTY;
            break;
        }
    }

    /// <summary>
    /// Checks whether the current connection states differ from the displayed animation states.
    /// Starts an animation if any state has changed.
    /// </summary>
    public void CheckNodeStateChanged()
    {
        for(int i = 0; i < nodeConectionStates.Length; i++)
        {
            if(nodeConectionStates[i] != animationStates[i])
            {
                StartAnimation();
                break;
            }
        }
    }

    /// <summary>
    /// Starts an animation transitioning the displayed colors to match the current connection states.
    /// Stops any previously running animation.
    /// </summary>
    public void StartAnimation()
    {
        animationStates = (NodeComponentConectionStates[])nodeConectionStates.Clone();

        if(_coroutine != null) _coroutineRunner.StopCoroutine(_coroutine);
        _coroutine = _coroutineRunner.StartCoroutine(AnimateColorChange());
    }

    // Gradually interpolates the material colors between the previous and current connection states.
    private IEnumerator AnimateColorChange()
    {
        Color[] start = new Color[4];
        Color[] end = new Color[4];

        for(int i = 0; i < 4; i++)
        {
            start[i] = materialPropertyBlock.GetColor("_Color_" + i);
            end[i] = nodeConectionStates[i].ToColor();
        }
        Color blend;
        float elapsed = 0f;
        yield return null;
        while(elapsed != _animDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _animDuration);
            for(int i = 0; i < 4; i++)
            {
                blend = Color.Lerp(start[i], end[i], t);
                materialPropertyBlock.SetColor("_Color_" + i, blend);
            }

            renderer.SetPropertyBlock(materialPropertyBlock);
            yield return null;
        }
        _coroutine = null;
    }
}