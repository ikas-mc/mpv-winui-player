#pragma once
#include "MpvInputBinding.g.h"

namespace winrt::mpv_winrt::implementation
{
    struct MpvInputBinding : MpvInputBindingT<MpvInputBinding>
    {
        MpvInputBinding(hstring const& key, hstring const& command, bool isWeak, hstring const& owner,
                        hstring const& section, hstring const& comment, int32_t priority)
            : m_key(key), m_command(command), m_isWeak(isWeak), m_owner(owner), m_section(section),
              m_comment(comment), m_priority(priority)
        {
        }

        hstring Key()
        {
            return m_key;
        }
        hstring Command()
        {
            return m_command;
        }
        bool IsWeak()
        {
            return m_isWeak;
        }
        hstring Owner()
        {
            return m_owner;
        }
        hstring Section()
        {
            return m_section;
        }
        hstring Comment()
        {
            return m_comment;
        }
        int32_t Priority()
        {
            return m_priority;
        }

    private:
        hstring m_key;
        hstring m_command;
        bool m_isWeak;
        hstring m_owner;
        hstring m_section;
        hstring m_comment;
        int32_t m_priority;
    };
}
