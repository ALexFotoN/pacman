using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed;
    private Vector3 _moveDirection;

    private void Start()
    {
        ChangeDirection();
    }

    private void Update()
    {
        transform.position += _moveDirection * _speed * Time.deltaTime;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ChangeDirection();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        ChangeDirection();
    }

    private void ChangeDirection()
    {
        _moveDirection = Vector3.zero;

        if (Random.value > 0.5f)
        {
            if(Random.value > 0.5f)
            {
                _moveDirection.x = -1;
            }
            else
            {
                _moveDirection.x = 1;
            }
        }
        else
        {
            if (Random.value > 0.5f)
            {
                _moveDirection.y = -1;
            }
            else
            {
                _moveDirection.y = 1;
            }
        }
    }
}
