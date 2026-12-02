using System;
using AwesomeAssertions;

namespace QuickJson.Tests;

public class JsonSpecs
{
    [Test]
    public void I_can_parse_JSON_containing_a_null_value()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            "null"
        );

        // Assert
        json.Should().BeOfType<JsonNull>();
    }

    [Test]
    public void I_can_parse_JSON_containing_a_true_value()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            "true"
        );

        var value = json.GetBool();

        // Assert
        value.Should().BeTrue();
    }

    [Test]
    public void I_can_parse_JSON_containing_a_false_value()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            "false"
        );

        var value = json.GetBool();

        // Assert
        value.Should().BeFalse();
    }

    [Test]
    public void I_can_parse_JSON_containing_an_integer_number()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            "1234"
        );

        var value = json.GetNumber();

        // Assert
        value.Should().Be(1234);
    }

    [Test]
    public void I_can_parse_JSON_containing_a_negative_integer_number()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            "-1234"
        );

        var value = json.GetNumber();

        // Assert
        value.Should().Be(-1234);
    }

    [Test]
    public void I_can_parse_JSON_containing_a_floating_point_number()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            "1234.56"
        );

        var value = json.GetNumber();

        // Assert
        value.Should().Be(1234.56);
    }

    [Test]
    public void I_can_parse_JSON_containing_a_negative_floating_point_number()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            "-1234.56"
        );

        var value = json.GetNumber();

        // Assert
        value.Should().Be(-1234.56);
    }

    [Test]
    public void I_can_parse_JSON_containing_a_floating_point_number_in_exponential_notation()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            "1234.56e-2"
        );

        var value = json.GetNumber();

        // Assert
        value.Should().Be(12.3456);
    }

    [Test]
    public void I_can_parse_JSON_containing_a_negative_floating_point_number_in_exponential_notation()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            "-1234.56e-2"
        );

        var value = json.GetNumber();

        // Assert
        value.Should().Be(-12.3456);
    }

    [Test]
    public void I_can_parse_JSON_containing_a_zero_number()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            "0"
        );

        var value = json.GetNumber();

        // Assert
        value.Should().Be(0);
    }

    [Test]
    public void I_can_parse_JSON_containing_a_string()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            """
            "foo"
            """
        );

        var value = json.GetString();

        // Assert
        value.Should().Be("foo");
    }

    [Test]
    public void I_can_parse_JSON_containing_an_empty_string()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            """
            ""
            """
        );

        var value = json.GetString();

        // Assert
        value.Should().Be("");
    }

    [Test]
    public void I_can_parse_JSON_containing_a_string_with_escaped_characters()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            """
            "\tfoo \\ \" \/ \b \f bar\r\n"
            """
        );

        var value = json.GetString();

        // Assert
        value.Should().Be("\tfoo \\ \" / \b \f bar\r\n");
    }

    [Test]
    public void I_can_parse_JSON_containing_a_string_with_invalid_escaped_characters()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            """
            "foo \x"
            """
        );

        var value = json.GetString();

        // Assert
        value.Should().Be("foo \\x");
    }

    [Test]
    public void I_can_parse_JSON_containing_a_string_with_an_escaped_unicode_literal()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            """
            "foo\u00f8bar"
            """
        );

        var value = json.GetString();

        // Assert
        value.Should().Be("fooøbar");
    }

    [Test]
    public void I_can_parse_JSON_containing_a_string_with_an_invalid_escaped_unicode_literal()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            """
            "foo \u123"
            """
        );

        var value = json.GetString();

        // Assert
        value.Should().Be("foo \\u123");
    }

    [Test]
    public void I_can_parse_JSON_containing_an_array()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            """
            [1, "foo", true]
            """
        );

        var value1 = json.GetChild(0).GetNumber();
        var value2 = json.GetChild(1).GetString();
        var value3 = json.GetChild(2).GetBool();

        // Assert
        value1.Should().Be(1);
        value2.Should().Be("foo");
        value3.Should().BeTrue();
    }

    [Test]
    public void I_can_parse_JSON_containing_an_object()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            """
            {
                "foo": 1,
                "bar": "zzz",
                "baz": true
            }
            """
        );

        var value1 = json.GetChild("foo").GetNumber();
        var value2 = json.GetChild("bar").GetString();
        var value3 = json.GetChild("baz").GetBool();

        // Assert
        value1.Should().Be(1);
        value2.Should().Be("zzz");
        value3.Should().BeTrue();
    }

    [Test]
    public void I_can_parse_JSON_containing_a_complex_nested_structure()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            """
            {
                "release": {
                    "version": "1.2.3",
                    "isLatest": true,
                    "size": 99999,
                    "files": [
                        {
                            "url": "https://example.com/1",
                            "name": "file1.txt"
                        },
                        {
                            "url": "https://example.com/2",
                            "name": "file2.txt"
                        }
                    ]
                }
            }
            """
        );

        var version = json.GetChild("release").GetChild("version").GetString();

        var isLatest = json.GetChild("release").GetChild("isLatest").GetBool();

        var size = json.GetChild("release").GetChild("size").GetNumber();

        var file1Url = json.GetChild("release")
            .GetChild("files")
            .GetChild(0)
            .GetChild("url")
            .GetString();

        var file1Name = json.GetChild("release")
            .GetChild("files")
            .GetChild(0)
            .GetChild("name")
            .GetString();

        var file2Url = json.GetChild("release")
            .GetChild("files")
            .GetChild(1)
            .GetChild("url")
            .GetString();

        var file2Name = json.GetChild("release")
            .GetChild("files")
            .GetChild(1)
            .GetChild("name")
            .GetString();

        // Assert
        version.Should().Be("1.2.3");
        isLatest.Should().BeTrue();
        size.Should().Be(99999);
        file1Url.Should().Be("https://example.com/1");
        file1Name.Should().Be("file1.txt");
        file2Url.Should().Be("https://example.com/2");
        file2Name.Should().Be("file2.txt");
    }

    [Test]
    public void I_can_parse_JSON_with_leading_whitespace()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            """   {"foo": "bar"}"""
        );

        var value = json.GetChild("foo").GetString();

        // Assert
        value.Should().Be("bar");
    }

    [Test]
    public void I_can_parse_JSON_with_trailing_whitespace()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            """{"foo": "bar"}   """
        );

        var value = json.GetChild("foo").GetString();

        // Assert
        value.Should().Be("bar");
    }

    [Test]
    public void I_can_parse_JSON_with_leading_and_trailing_whitespace()
    {
        // Act
        var json = Json.Parse(
            // lang=json
            """   {"foo": "bar"}   """
        );

        var value = json.GetChild("foo").GetString();

        // Assert
        value.Should().Be("bar");
    }

    [Test]
    public void I_can_try_to_parse_malformed_JSON_and_get_an_error()
    {
        // Act
        var act = () => Json.Parse("[abc}");

        // Assert
        act.Should().ThrowExactly<InvalidOperationException>();
    }

    [Test]
    public void I_can_try_to_safely_parse_malformed_JSON_and_get_null()
    {
        // Act
        var json = Json.TryParse("[abc}");

        // Assert
        json.Should().BeNull();
    }

    [Test]
    public void I_can_try_to_parse_JSON_with_unexpected_trailing_characters_and_get_an_error()
    {
        // Act
        var act = () => Json.Parse("true_");

        // Assert
        act.Should().ThrowExactly<InvalidOperationException>();
    }

    [Test]
    public void I_can_try_to_extract_a_value_of_mismatching_type_and_get_an_error()
    {
        // Arrange
        var json = Json.Parse(
            // lang=json
            "null"
        );

        // Act
        var actBool = () => json.GetBool();
        var actNumber = () => json.GetNumber();
        var actString = () => json.GetString();

        // Assert
        actBool.Should().Throw<InvalidOperationException>();
        actNumber.Should().Throw<InvalidOperationException>();
        actString.Should().Throw<InvalidOperationException>();
    }

    [Test]
    public void I_can_try_to_safely_extract_a_value_of_mismatching_type_and_get_null()
    {
        // Arrange
        var json = Json.Parse(
            // lang=json
            "null"
        );

        // Act
        var asBool = json.TryGetBool();
        var asNumber = json.TryGetNumber();
        var asString = json.TryGetString();

        // Assert
        asBool.Should().BeNull();
        asNumber.Should().BeNull();
        asString.Should().BeNull();
    }

    [Test]
    public void I_can_try_to_extract_a_non_existing_child_of_an_array_and_get_an_error()
    {
        // Arrange
        var json = Json.Parse(
            // lang=json
            """
            [1, 2, 3]
            """
        );

        // Act
        var act1 = () => json.GetChild(-1);
        var act2 = () => json.GetChild(5);

        // Assert
        act1.Should().Throw<InvalidOperationException>();
        act2.Should().Throw<InvalidOperationException>();
    }

    [Test]
    public void I_can_try_to_safely_extract_a_non_existing_child_of_an_array_and_get_null()
    {
        // Arrange
        var json = Json.Parse(
            // lang=json
            """
            [1, 2, 3]
            """
        );

        // Act
        var child1 = json.TryGetChild(-1);
        var child2 = json.TryGetChild(5);

        // Assert
        child1.Should().BeNull();
        child2.Should().BeNull();
    }

    [Test]
    public void I_can_try_to_extract_a_non_existing_child_of_an_object_and_get_an_error()
    {
        // Arrange
        var json = Json.Parse(
            // lang=json
            """
            {"foo": "bar"}
            """
        );

        // Act
        var act = () => json.GetChild("baz");

        // Assert
        act.Should().Throw<InvalidOperationException>();
    }

    [Test]
    public void I_can_try_to_safely_extract_a_non_existing_child_of_an_object_and_get_null()
    {
        // Arrange
        var json = Json.Parse(
            // lang=json
            """
            {"foo": "bar"}
            """
        );

        // Act
        var child = json.TryGetChild("baz");

        // Assert
        child.Should().BeNull();
    }
}
