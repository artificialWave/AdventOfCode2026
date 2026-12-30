using System;
using System.Collections.Generic;
using System.Text;

namespace Day2
{
    public static class Robot
    {
        private static readonly string _pattern = "roygbv";

        public static int PerformActions(char[] actions)
        {
            int position = 0;
            var currentSequence = _pattern;

            foreach (var action in actions)
            {
                position = GetActionPosition(action, position, ref currentSequence);
            }

            return position;
        }

        public static int RearrangeAndPerformActions(char[] actions)
        {
            int position = 0;
            var currentSequence = _pattern;

            var leftoverActions = new List<char>(actions);

            for(var i = 0; i < actions.Length; i++){

                currentSequence += _pattern;

                var possibleActions = leftoverActions.Distinct().ToList();

                var bestAction = possibleActions.MaxBy(a => GetActionPosition(a, position, ref currentSequence));
                position = GetActionPosition(bestAction, position, ref currentSequence);

                leftoverActions.Remove(bestAction);
            }

            return position;
        }

        private static int GetActionPosition(char action, int position, ref string currentSequence)
        {
            currentSequence += _pattern;

            var nextLetter = currentSequence[position + 1];
            position++;

            while (nextLetter != action)
            {
                position++;
                if (position >= currentSequence.Length)
                    currentSequence += _pattern;

                nextLetter = currentSequence[position];
            }

            return position;
        }
    }
}