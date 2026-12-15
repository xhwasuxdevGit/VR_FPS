using System;
using TMPro;
using UnityEngine;

public class HPText : MonoBehaviour
{
   [SerializeField] private PlayerHP _playerHP;
   [SerializeField] private TMP_Text _text;

   private void OnEnable()
   {
      BindEvents();
   }

   private void Start()
   {
      ApplyHP(_playerHP.CurrentHP);
   }

   private void OnDisable()
   {
      UnBindEvents();
   }

   private void BindEvents()
   {
      _playerHP.HPChanged += ApplyHP;
   }

   private void UnBindEvents()
   {
      _playerHP.HPChanged -= ApplyHP;
   }
   private void ApplyHP(int currentHP)
   {
      _text.text = currentHP.ToString();
   }
}
