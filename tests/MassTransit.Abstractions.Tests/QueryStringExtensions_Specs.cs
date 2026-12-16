namespace MassTransit.Abstractions.Tests
{
    using System;
    using System.Linq;
    using Internals;
    using NUnit.Framework;


    [TestFixture]
    public class Using_the_query_string_extensions
    {
        [Test]
        public void Should_preserve_equals_signs_in_try_get_value()
        {
            var uri = new Uri("rabbitmq://localhost/queue?token=abc==&filter=a=b");

            Assert.Multiple(() =>
            {
                Assert.That(uri.TryGetValueFromQueryString("token", out var token), Is.True);
                Assert.That(token, Is.EqualTo("abc=="));

                Assert.That(uri.TryGetValueFromQueryString("filter", out var filter), Is.True);
                Assert.That(filter, Is.EqualTo("a=b"));
            });
        }

        [Test]
        public void Should_preserve_equals_signs_in_split_query_string()
        {
            var uri = new Uri("sql://localhost/db?token=abc==&flag&other=x=y");

            var pairs = uri.SplitQueryString().ToArray();

            Assert.That(pairs, Is.EqualTo(new (string, string)[]
            {
                ("token", "abc=="),
                ("flag", null!),
                ("other", "x=y")
            }));
        }
    }
}
