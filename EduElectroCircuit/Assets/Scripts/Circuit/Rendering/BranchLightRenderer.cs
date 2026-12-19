/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: BranchLightRenderer
 */

using UnityEngine;

/// <summary>
/// Manages the visual connection states and transition animations
/// of the incoming and outgoing branches.
/// </summary>
[System.Serializable]
public class BranchLightRenderer: MonoBehaviour
{
    [SerializeField] private GameObject _branchIN;
    [SerializeField] private GameObject _branchOUT;
    
    [SerializeField] private float _animDuration = 2.5f;
    private BranchConectionState _branchInState;
    private BranchConectionState _branchOutState;

    /// <summary>
    /// Initializes the connection states and their renderers,
    /// then assigns this renderer to the associated branch nodes.
    /// </summary>
    public void Awake() {
        if(_branchIN != null)
        {
            _branchInState = new BranchConectionState();
            _branchInState.InitBranchConectionState(_branchIN, _animDuration, this);
            _branchIN.GetComponent<Node_Branch>().InitLightRenderer(this);
        }
        _branchOutState = new BranchConectionState();
        _branchOutState.InitBranchConectionState(_branchOUT, _animDuration, this);

        _branchOUT.GetComponent<Node_Branch>().InitLightRenderer(this);

    }

    /// <summary>
    /// Updates the visual connection states of the specified branch
    /// and starts an animation if any of its states have changed.
    /// </summary>
    /// <param name="branchConnected">
    /// Indicates which individual branch connections are connected.
    /// </param>
    /// <param name="nodeConnected">
    /// Indicates whether the main node connection is active.
    /// If <see langword="null"/>, the current node connection state is left unchanged.
    /// </param>
    /// <param name="type">
    /// Specifies whether the incoming or outgoing branch state should be updated.
    /// </param>
    public void SetBranchConectionLight(bool[] branchConnected, bool? nodeConnected, NodeType type)
    {
        switch(type)
        {
            case NodeType.BRANCH_OUT:
                _branchOutState.UpdateConectionState(branchConnected, nodeConnected, type);
                _branchOutState.CheckNodeStateChanged();
            break;
            case NodeType.BRANCH_IN:
                if(_branchIN != null)
                {
                    _branchInState.UpdateConectionState(branchConnected, nodeConnected, type);
                    _branchInState.CheckNodeStateChanged();
                }
            break;
        }
    }
}