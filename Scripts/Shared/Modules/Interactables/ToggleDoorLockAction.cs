using Godot;
using System.Linq;
using MyFathersHomeProject.Scripts.Shared.Constants;
using MyFathersHomeProject.Scripts.Shared.Modules.Door;

namespace MyFathersHomeProject.Scripts.Shared.Modules.Interactables;

[GlobalClass]
public partial class ToggleDoorLockAction : Node, IAction
{
	[Export] public string DoorName = "";

	public void Action()
	{
		var tree = GetTree();
		
		var doorNodes = tree.GetNodesInGroup(NodeGroup.Door);
		var nodes = doorNodes.Cast<DoorModule>().ToList();
		
		foreach (var node in nodes.Where(node => node.DoorName == DoorName))
		{
			node.Locked = !node.Locked;
			break;
		}
	}
}