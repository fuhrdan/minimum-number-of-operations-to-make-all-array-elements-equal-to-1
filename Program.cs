//*****************************************************************************
//** 2654. Minimum Number of Operations to Make All Array Elements Equal to 1 **
//*****************************************************************************
//** Numbers twist with greatest care,                                       **
//** Seeking one from pairs so rare.                                         **
//** Through gcd their fate is spun,                                         **
//** Till unity brings the answer one.                                       **
//*****************************************************************************

int gcd(int a, int b)
{
    while (b != 0)
    {
        int temp = b;
        b = a % b;
        a = temp;
    }
    return a;
}

int minOperations(int* nums, int numsSize)
{
    int num1 = 0;
    int g = 0;
    for (int i = 0; i < numsSize; i++)
    {
        if (nums[i] == 1)
        {
            num1++;
        }
        g = gcd(g, nums[i]);
    }

    if (num1 > 0)
    {
        return numsSize - num1;
    }

    if (g > 1)
    {
        return -1;
    }

    int min_len = numsSize;
    for (int i = 0; i < numsSize; i++)
    {
        int g2 = 0;
        for (int j = i; j < numsSize; j++)
        {
            g2 = gcd(g2, nums[j]);
            if (g2 == 1)
            {
                int len = j - i + 1;
                if (len < min_len)
                {
                    min_len = len;
                }
                break;
            }
        }
    }

    return min_len + numsSize - 2;
}