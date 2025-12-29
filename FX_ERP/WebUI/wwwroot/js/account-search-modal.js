/**
 * Account Search Modal - Reusable Component
 * Usage: Include this script after jQuery and Bootstrap
 * 
 * Initialize with: AccountSearchModal.init(accountsData, options);
 */

var AccountSearchModal = (function () {
    'use strict';

    var accountsData = [];
    var config = {
        modalId: '#accountSearchModal',
        searchInputId: '#accountSearchTerm',
        tableId: '#accountSearchResultTable',
        noResultsId: '#accountSearchNoResults',
        targetCodeInput: null,  // Will be set dynamically
        targetNameSelect: null, // Will be set dynamically
        onSelect: null          // Custom callback function
    };

    /**
     * Initialize the account search modal
     * @param {Array} data - Array of account objects
     * @param {Object} options - Configuration options
     */
    function init(data, options) {
        accountsData = data || [];

        // Merge options with default config
        if (options) {
            config = Object.assign({}, config, options);
        }

        setupEventListeners();
        console.log('✅ Account Search Modal initialized with', accountsData.length, 'accounts');

        // Log first account to see structure
        if (accountsData.length > 0) {
            console.log('📋 Sample account structure:', accountsData[0]);
        }
    }

    /**
     * Get property value with case-insensitive property name
     * Handles both lowercase (code) and capitalized (Code) property names
     */
    function getProp(obj, propName) {
        if (!obj) return undefined;

        // Try exact match first
        if (obj[propName] !== undefined) return obj[propName];

        // Try capitalized version
        var capitalized = propName.charAt(0).toUpperCase() + propName.slice(1);
        if (obj[capitalized] !== undefined) return obj[capitalized];

        // Try lowercase version
        var lowercase = propName.toLowerCase();
        if (obj[lowercase] !== undefined) return obj[lowercase];

        return undefined; // Return undefined if not found, so we can check for it
    }

    /**
     * Setup event listeners
     */
    function setupEventListeners() {
        // Search input keyup event
        $(document).off('keyup', config.searchInputId).on('keyup', config.searchInputId, function () {
            var term = $(this).val().toLowerCase().trim();
            filterAndPopulate(term);
        });

        // Select account button click
        $(document).off('click', '.btnSelectAccount').on('click', '.btnSelectAccount', function () {
            var code = $(this).data('code');
            var chId = $(this).data('chid');
            var name = $(this).data('name');

            selectAccount(code, chId, name);
        });

        // Row click event (alternative to button click)
        $(document).off('click', config.tableId + ' tbody tr').on('click', config.tableId + ' tbody tr', function () {
            var btn = $(this).find('.btnSelectAccount');
            if (btn.length) {
                btn.click();
            }
        });

        // Clear search when modal is hidden
        $(config.modalId).on('hidden.bs.modal', function () {
            $(config.searchInputId).val('');
        });

        // Populate table when modal is shown
        $(config.modalId).on('shown.bs.modal', function () {
            $(config.searchInputId).focus();
            populateTable(accountsData);
        });
    }

    /**
     * Filter accounts and populate table
     * @param {string} term - Search term
     */
    function filterAndPopulate(term) {
        if (!term) {
            populateTable(accountsData);
            return;
        }

        var filtered = accountsData.filter(function (account) {
            var code = (getProp(account, 'code') || '').toString().toLowerCase();
            var nameEng = (getProp(account, 'nameEng') || '').toString().toLowerCase();
            var nameAr = (getProp(account, 'nameAr') || '').toString().toLowerCase();
            var chId = (getProp(account, 'chId') || '').toString().toLowerCase();

            return code.includes(term) ||
                nameEng.includes(term) ||
                nameAr.includes(term) ||
                chId.includes(term);
        });

        populateTable(filtered);
    }

    /**
     * Populate the table with account data
     * @param {Array} data - Array of account objects to display
     */
    function populateTable(data) {
        var tbody = $(config.tableId + ' tbody');
        tbody.empty();

        if (!data || data.length === 0) {
            $(config.noResultsId).show();
            return;
        }

        $(config.noResultsId).hide();

        // Debug: Log the first item in detail
        if (data.length > 0) {
            console.log('🔍 First account object (Full):', JSON.stringify(data[0]));
            var keys = Object.keys(data[0]);
            console.log('🔍 Available keys:', keys);

            // Test getProp
            var testChId = getProp(data[0], 'chId');
            console.log('🔍 getProp(obj, "chId") result:', testChId);
        }

        data.forEach(function (account) {
            var code = getProp(account, 'code') || '';

            // Try multiple property names for ID
            var chId = getProp(account, 'chId');
            if (chId === undefined || chId === null) {
                chId = getProp(account, 'id');
            }
            if (chId === undefined || chId === null) {
                chId = getProp(account, 'ID');
            }
            if (chId === undefined || chId === null) {
                chId = getProp(account, 'AccountID');
            }

            // Ensure chId is valid for HTML attribute
            if (chId === undefined || chId === null) chId = '';

            var nameEng = getProp(account, 'nameEng') || '';
            var nameAr = getProp(account, 'nameAr') || '';

            var row = `
                <tr>
                <td>${escapeHtml(chId)}</td>
                    <td>${escapeHtml(code)}</td>
                    <td>${escapeHtml(nameEng)}</td>
                    <td>${escapeHtml(nameAr)}</td>
                    <td class="text-center">
                        <button class="btn btn-sm btn-success btnSelectAccount" 
                                data-code="${escapeHtml(code)}" 
                                data-chid="${escapeHtml(chId)}" 
                                data-name="${escapeHtml(nameEng)}">
                            <i class="fas fa-check"></i> Select
                        </button>
                    </td>
                </tr>
            `;
            tbody.append(row);
        });
    }

    /**
     * Handle account selection
     * @param {string} code - Account code
     * @param {string} chId - Account ChId
     * @param {string} name - Account name
     */
    function selectAccount(code, chId, name) {
        console.log('📋 Account selected:', { code: code, chId: chId, name: name });

        var $codeInput = $(config.targetCodeInput);
        var $nameSelect = $(config.targetNameSelect);

        // Temporarily disable change handlers
        if ($codeInput.length) $codeInput.off('change.accountSync');
        if ($nameSelect.length) $nameSelect.off('change.accountSync');

        // Set the code input
        if ($codeInput.length) {
            $codeInput.val(code);
            console.log('✅ Code input set to:', code);
        }

        // Set the dropdown - try multiple approaches to ensure it works
        if ($nameSelect.length) {
            // First, try to find the matching option
            var $matchingOption = $nameSelect.find('option').filter(function () {
                return $(this).val() == chId;
            });

            if ($matchingOption.length > 0) {
                // Found matching option - set it
                $nameSelect.val($matchingOption.val());
                console.log('✅ Dropdown set to:', name, '(ChId:', chId, ')');
            } else {
                // Try setting directly with type coercion
                $nameSelect.val(chId);

                // If still not set, try as string
                if (!$nameSelect.val()) {
                    $nameSelect.val(String(chId));
                }

                // If still not set, try as number
                if (!$nameSelect.val()) {
                    $nameSelect.val(Number(chId));
                }

                // Final check
                if ($nameSelect.val()) {
                    console.log('✅ Dropdown set to:', $nameSelect.find('option:selected').text());
                } else {
                    console.error('❌ Could not set dropdown. ChId:', chId, 'not found in options');
                }
            }

            // Force a visual refresh
            $nameSelect.trigger('chosen:updated');
            $nameSelect[0].dispatchEvent(new Event('change', { bubbles: true }));
        }

        // Re-attach handlers after delay
        setTimeout(function () {
            if (typeof setupSyncHandlers === 'function') {
                setupSyncHandlers();
            }
        }, 150);

        // Custom callback
        if (typeof config.onSelect === 'function') {
            config.onSelect({ code: code, chId: chId, name: name });
        }

        // Hide modal
        $(config.modalId).modal('hide');
    }

    /**
     * Setup synchronization handlers (called from page)
     */
    function setupSyncHandlers() {
        // This will be called from the page's initialization code
        // to re-attach the sync handlers after modal selection
    }

    /**
     * Open the modal with specific target inputs
     * @param {string} codeInputSelector - Selector for the code input field
     * @param {string} nameSelectSelector - Selector for the name dropdown
     */
    function open(codeInputSelector, nameSelectSelector) {
        config.targetCodeInput = codeInputSelector;
        config.targetNameSelect = nameSelectSelector;

        $(config.modalId).modal('show');
    }

    /**
     * Escape HTML to prevent XSS
     * @param {string} text - Text to escape
     * @returns {string} Escaped text
     */
    function escapeHtml(text) {
        if (text === null || text === undefined) return '';
        var map = {
            '&': '&amp;',
            '<': '&lt;',
            '>': '&gt;',
            '"': '&quot;',
            "'": '&#039;'
        };
        return text.toString().replace(/[&<>"']/g, function (m) { return map[m]; });
    }

    /**
     * Update the accounts data
     * @param {Array} data - New array of account objects
     */
    function updateData(data) {
        accountsData = data || [];
        console.log('🔄 Account data updated:', accountsData.length, 'accounts');
    }

    // Public API
    return {
        init: init,
        open: open,
        updateData: updateData,
        selectAccount: selectAccount,
        setupSyncHandlers: setupSyncHandlers  // Can be overridden by page
    };
})();
