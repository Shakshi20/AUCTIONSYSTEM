// --- dashboard.js: Logic for the User Dashboard ---

document.addEventListener('DOMContentLoaded', function () {
    const tabs = document.querySelectorAll('.tab-btn');
    const tableBody = document.getElementById('bids-table-body');

    // Inside dashboard.js
    function fetchDashboardData() {
        fetch('/Auction/GetBidsData') // API endpoint URL
            .then(response => response.json())
            .then(data => {
                // Replace mockBidsData with the actual data received
                // Then call your renderBids(data) function
                renderBids(data, 'active');
                updateMetrics(data); // function to update the metric cards
            })
            .catch(error => console.error('Error fetching bids:', error));
    }

    // 2. Function to format milliseconds into H:M:S
    function formatTime(ms) {
        if (ms <= 0) return 'Closed';
        const s = Math.floor(ms / 1000);
        const d = Math.floor(s / 86400);
        const h = Math.floor((s % 86400) / 3600);
        const m = Math.floor((s % 3600) / 60);
        const sec = s % 60;
        let timeString = '';
        if (d > 0) timeString += `${d}d `;
        if (h > 0) timeString += `${h}h `;
        if (m > 0 && d === 0) timeString += `${m}m `;
        if (s > 0 && d === 0 && h === 0) timeString += `${sec}s`;

        return timeString.trim();
    }

    // 3. Function to render the table rows based on filtered data
    function renderBids(filter) {
        // Filter the mock data based on the active tab
        const filteredData = mockBidsData.filter(bid => {
            if (filter === 'outbid') return bid.status === 'Outbid';
            if (filter === 'checkout') return bid.isWon === true;
            // 'active' filter includes Winning, Outbid, and not yet Won
            return bid.status === 'Winning' || bid.status === 'Outbid';
        });

        tableBody.innerHTML = ''; // Clear existing rows

        if (filteredData.length === 0) {
            tableBody.innerHTML = `<tr><td colspan="6" class="loading-state">No auctions found in this category.</td></tr>`;
            return;
        }

        filteredData.forEach(bid => {
            let statusBadge = '';
            let actionButton = '';
            let rowClass = '';

            if (bid.isWon) {
                statusBadge = `<span class="status-badge win">WON</span>`;
                actionButton = `<button class="btn btn-checkout" data-id="${bid.id}">Checkout</button>`;
                rowClass = 'status-win-current';
            } else if (bid.status === 'Winning') {
                statusBadge = `<span class="status-badge win">Winning</span>`;
                actionButton = `<button class="btn btn-increase" data-id="${bid.id}">Increase Bid</button>`;
                rowClass = 'status-win-current';
            } else if (bid.status === 'Outbid') {
                statusBadge = `<span class="status-badge outbid">Outbid</span>`;
                actionButton = `<button class="btn btn-re-bid" data-id="${bid.id}">Re-bid ($${bid.highBid + 5})</button>`;
                rowClass = 'status-outbid';
            }

            const timeDisplay = formatTime(bid.timeRemaining);

            const row = `
                <tr class="${rowClass}">
                    <td><strong>${bid.item}</strong></td>
                    <td>$${bid.yourBid.toFixed(2)}</td>
                    <td>$${bid.highBid.toFixed(2)}</td>
                    <td>${statusBadge}</td>
                    <td class="time-countdown" data-time="${bid.timeRemaining}">${timeDisplay}</td>
                    <td>${actionButton}</td>
                </tr>
            `;
            tableBody.insertAdjacentHTML('beforeend', row);
        });
    }

    // 4. Handle Tab Clicks
    tabs.forEach(tab => {
        tab.addEventListener('click', function () {
            // Remove 'active' class from all tabs
            tabs.forEach(t => t.classList.remove('active'));
            // Add 'active' class to the clicked tab
            this.classList.add('active');

            // Render table based on the data-tab attribute
            const filter = this.getAttribute('data-tab');
            renderBids(filter);
        });
    });

    // 5. Initial Load and Metric Update
    function initializeDashboard() {
        const activeBids = mockBidsData.filter(b => !b.isWon && b.status !== 'Won').length;
        const outbid = mockBidsData.filter(b => b.status === 'Outbid').length;
        const wonCheckout = mockBidsData.filter(b => b.isWon).length;

        document.getElementById('activeBidsCount').textContent = activeBids;
        document.getElementById('outbid-count').textContent = outbid;
        document.getElementById('checkout-count').textContent = wonCheckout;

        // Render the default 'Active Bids' view
        renderBids('active');
    }

    // Initialize and start the time countdowns (conceptual)
    initializeDashboard();

    // Note: A real implementation would require a dedicated
    // function running every second to update the 'time-countdown' cells.
});