using System;

namespace Decorator.Examples
{
    class MainApp
    {
        static void Main()
        {
            ChristmasTree tree = new ChristmasTree();
            BallsDecorator balls = new BallsDecorator();
            StarDecorator star = new StarDecorator();

            tree.Operation();
            balls.Operation();
            star.Operation();

            Console.Read();
        }
    }

    abstract class Component
    {
        public abstract void Operation();
    }

    class ChristmasTree : Component
    {
        public override void Operation()
        {
            Console.WriteLine(" This is a Christmas Tree");
        }
    }

    abstract class Decorator : Component
    {
        protected Component component;

        public void SetComponent(Component component)
        {
            this.component = component;
        }
        public override void Operation()
        {
            if (component != null)
            {
                component.Operation();
            }
        }
    }


    class BallsDecorator : Decorator
    {
        public override void Operation()
        {
            base.Operation();
            Console.WriteLine(" The tree is decorated with Christmas balls");
        }
    }


    class StarDecorator : Decorator
    {
        public override void Operation()
        {
            base.Operation();
            Console.WriteLine(" The tree has a shining star on top");
        }
    }
}

