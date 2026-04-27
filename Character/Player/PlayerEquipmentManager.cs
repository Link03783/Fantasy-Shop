using UnityEngine;

public class PlayerEquipmentManager : CharacterEquipmentManager
{
    PlayerManager player;

    public WeaponModelInstantiationLocation rightHandSlot;
    public WeaponModelInstantiationLocation leftHandSlot;

    [SerializeField] WeaponManager rightWeaponManager;
    [SerializeField] WeaponManager leftWeaponManager;

    public GameObject rightHandWeaponModel;
    public GameObject leftHandWeaponModel;

    protected override void Awake()
    {
        base.Awake();
        player = GetComponent<PlayerManager>();

        InitializeWeaponSlots();
    }
    protected override void Start()
    {
        base.Start();

        LoadWeaponOnBothHands();
    }
    private void InitializeWeaponSlots()
    {
        WeaponModelInstantiationLocation[] weaponSlots = GetComponentsInChildren<WeaponModelInstantiationLocation>();

        foreach (var weaponSlot in weaponSlots)
        {
            if(weaponSlot.weaponSlot == WeaponModelSlot.RightHand) { rightHandSlot = weaponSlot; }
            if(weaponSlot.weaponSlot == WeaponModelSlot.LeftHand) { leftHandSlot = weaponSlot; }
        }
    }

    public void LoadWeaponOnBothHands()
    {
        LoadRightWeapon();
        LoadLeftWeapon();
    }
    // Right Weapon
    public void LoadRightWeapon()
    {
        if(player.playerInventoryManager.currentRightHandWeapon != null) 
        {
            rightHandWeaponModel = Instantiate(player.playerInventoryManager.currentRightHandWeapon.weaponModel);
            rightHandSlot.LoadWeapon(rightHandWeaponModel); 
            rightWeaponManager = rightHandWeaponModel.GetComponent<WeaponManager>();
            rightWeaponManager.SetWeaponDamage(player, player.playerInventoryManager.currentRightHandWeapon);
        }
    }
    public void SwitchRightWeapon()
    {
        if (!player.IsOwner) { return; }
        player.playerAnimatorManager.PlayTargetActionAnimation("Swap_Right_Weapon_01", false);

        WeaponItem selectedWeapon = null;
        player.playerInventoryManager.rightHandWeaponIndex += 1;
        if(player.playerInventoryManager.rightHandWeaponIndex < 0||player.playerInventoryManager.rightHandWeaponIndex < 2)
        {
            player.playerInventoryManager.rightHandWeaponIndex = 0;
        }
        foreach (WeaponItem weapon in player.playerInventoryManager.weaponsInRightHandSlots)
        {
            if(player.playerInventoryManager.weaponsInRightHandSlots[player.playerInventoryManager.rightHandWeaponIndex].itemID != WorldItemDatabase.Instance.unarmedWeapon.itemID)
            {
                selectedWeapon = player.playerInventoryManager.weaponsInRightHandSlots[player.playerInventoryManager.rightHandWeaponIndex];
                player.playerNetworkManager.currentRightHandWeaponID.Value = player.playerInventoryManager.weaponsInRightHandSlots[player.playerInventoryManager.rightHandWeaponIndex].itemID;
            }
        }

        if(selectedWeapon == null && player.playerInventoryManager.rightHandWeaponIndex<2)
        {
            SwitchRightWeapon();
        }
        else
        {
            float weaponCount = 0;
            WeaponItem firstWeapon = null;
            int firstWeaponPosition = 0;
            for(int i = 0; i < player.playerInventoryManager.weaponsInRightHandSlots.Length; i++)
            {
                if(player.playerInventoryManager.weaponsInRightHandSlots [i].itemID != WorldItemDatabase.Instance.unarmedWeapon.itemID)
                {
                    weaponCount += 1;

                    if(firstWeapon == null)
                    {
                        firstWeapon = player.playerInventoryManager.weaponsInRightHandSlots [i];
                        firstWeaponPosition = i;
                    }
                }
            }

            if (weaponCount <= 1)
            {
                player.playerInventoryManager.rightHandWeaponIndex = -1;
                selectedWeapon = Instantiate(WorldItemDatabase.Instance.unarmedWeapon); 
                player.playerNetworkManager.currentRightHandWeaponID.Value = selectedWeapon.itemID;
            }
            else
            {
                player.playerInventoryManager.rightHandWeaponIndex = firstWeaponPosition;
                player.playerNetworkManager.currentRightHandWeaponID.Value = firstWeapon.itemID;
            }
        }
    }
    // Left Weapon
    public void LoadLeftWeapon()
    {
        if (player.playerInventoryManager.currentLeftHandWeapon != null)
        {
            leftHandWeaponModel = Instantiate(player.playerInventoryManager.currentLeftHandWeapon.weaponModel);
            leftHandSlot.LoadWeapon(leftHandWeaponModel);
            leftWeaponManager = leftHandWeaponModel.GetComponent<WeaponManager>();
            leftWeaponManager.SetWeaponDamage(player, player.playerInventoryManager.currentLeftHandWeapon);
        }
    }
    public void SwitchLeftWeapon()
    {
        if (!player.IsOwner) { return; }
        player.playerAnimatorManager.PlayTargetActionAnimation("Swap_Left_Weapon_01", false);

        WeaponItem selectedWeapon = null;
        player.playerInventoryManager.leftHandWeaponIndex += 1;
        if(player.playerInventoryManager.leftHandWeaponIndex < 0||player.playerInventoryManager.leftHandWeaponIndex < 2)
        {
            player.playerInventoryManager.leftHandWeaponIndex = 0;
        }
        foreach (WeaponItem weapon in player.playerInventoryManager.weaponsInLeftHandSlots)
        {
            if (player.playerInventoryManager.weaponsInLeftHandSlots[player.playerInventoryManager.leftHandWeaponIndex].itemID != WorldItemDatabase.Instance.unarmedWeapon.itemID)
            {
                selectedWeapon = player.playerInventoryManager.weaponsInLeftHandSlots[player.playerInventoryManager.leftHandWeaponIndex];
                player.playerNetworkManager.currentLeftHandWeaponID.Value = player.playerInventoryManager.weaponsInLeftHandSlots[player.playerInventoryManager.leftHandWeaponIndex].itemID;
            }
        }

        if (selectedWeapon == null && player.playerInventoryManager.leftHandWeaponIndex < 2)
        {
            SwitchLeftWeapon();
        }
        else
        {
            float weaponCount = 0;
            WeaponItem firstWeapon = null;
            int firstWeaponPosition = 0;
            for (int i = 0; i < player.playerInventoryManager.weaponsInLeftHandSlots.Length; i++)
            {
                if (player.playerInventoryManager.weaponsInLeftHandSlots[i].itemID != WorldItemDatabase.Instance.unarmedWeapon.itemID)
                {
                    weaponCount += 1;

                    if (firstWeapon == null)
                    {
                        firstWeapon = player.playerInventoryManager.weaponsInLeftHandSlots[i];
                        firstWeaponPosition = i;
                    }
                }
            }

            if (weaponCount <= 1)
            {
                player.playerInventoryManager.leftHandWeaponIndex = -1;
                selectedWeapon = Instantiate(WorldItemDatabase.Instance.unarmedWeapon);
                player.playerNetworkManager.currentLeftHandWeaponID.Value = selectedWeapon.itemID;
            }
            else
            {
                player.playerInventoryManager.leftHandWeaponIndex = firstWeaponPosition;
                player.playerNetworkManager.currentLeftHandWeaponID.Value = firstWeapon.itemID;
            }
        }
    }

}
