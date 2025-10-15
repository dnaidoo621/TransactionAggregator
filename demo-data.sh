#!/bin/bash
set -e

echo "================================================"
echo "Transaction Aggregation API - Demo Data Loader"
echo "Populating Multiple Customer Datasets"
echo "================================================"
echo ""

# Get authentication token
echo "🔐 Authenticating..."
LOGIN_RESPONSE=$(curl -s -X POST "http://localhost:5175/api/v1/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"username":"john.developer","password":"Demo@2025"}')

TOKEN=$(echo $LOGIN_RESPONSE | jq -r '.accessToken')

if [ "$TOKEN" = "null" ] || [ -z "$TOKEN" ]; then
    echo "❌ Authentication failed"
    echo $LOGIN_RESPONSE | jq
    exit 1
fi

echo "✅ Authentication successful"
echo ""

# Define customer profiles for demo
declare -a CUSTOMERS=(
    "CUST001:Premium Banking Customer"
    "CUST002:Young Professional"
    "CUST003:Family Account Holder"
    "EXEC001:Executive Account"
    "CORP001:Corporate Account"
    "STUD001:Student Account"
    "RETR001:Retirement Account"
    "BUSI001:Small Business Owner"
)

echo "📊 Populating transaction data for ${#CUSTOMERS[@]} customer profiles..."
echo ""

# Populate each customer
for customer_info in "${CUSTOMERS[@]}"; do
    IFS=':' read -r customer_id description <<< "$customer_info"
    
    echo "Loading: $customer_id ($description)"
    
    # Refresh transactions for this customer
    REFRESH_RESPONSE=$(curl -s -X POST "http://localhost:5175/api/v1/transactions/$customer_id/refresh" \
      -H "Authorization: Bearer $TOKEN" \
      -H "Content-Type: application/json")
    
    # Extract metrics
    TOTAL_FETCHED=$(echo $REFRESH_RESPONSE | jq -r '.totalFetched // 0')
    NEW_TRANSACTIONS=$(echo $REFRESH_RESPONSE | jq -r '.newTransactions // 0')
    DURATION=$(echo $REFRESH_RESPONSE | jq -r '.duration // "N/A"')
    
    echo "  ✅ Fetched: $TOTAL_FETCHED | New: $NEW_TRANSACTIONS | Duration: $DURATION"
    
    # Brief pause to simulate realistic load
    sleep 0.5
done

echo ""
echo "🎯 Demo Data Population Complete!"
echo ""

# Show summary statistics
echo "📈 Demo Database Summary:"
echo "========================="

for customer_info in "${CUSTOMERS[@]}"; do
    IFS=':' read -r customer_id description <<< "$customer_info"
    
    # Get transaction count for this customer
    TRANSACTIONS=$(curl -s "http://localhost:5175/api/v1/transactions/$customer_id?pageSize=1" \
      -H "Authorization: Bearer $TOKEN")
    
    COUNT=$(echo $TRANSACTIONS | jq -r '.totalCount // 0')
    
    printf "%-12s %s (%s transactions)\n" "$customer_id" "$description" "$COUNT"
done

echo ""
echo "🌐 Ready for Demo!"
echo "  • Swagger UI: http://localhost:5175/swagger"
echo "  • Health Check: http://localhost:5175/health"
echo ""
echo "💡 Demo Tips:"
echo "  1. Use different customer IDs to show varied transaction patterns"
echo "  2. Filter by categories: Groceries, Dining, Transportation, etc."
echo "  3. Try date range filtering and pagination"
echo "  4. Show spending summaries and analytics"
echo "  5. Demonstrate the 3-source aggregation feature"